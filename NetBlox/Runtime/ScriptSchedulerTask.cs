using System.Diagnostics;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Debugging;
using NetBlox.Instances.Scripts;
using NetBlox.Instances.Services;

namespace NetBlox.Runtime;

public class ScriptSchedulerTask : GameSchedulerTask
{
    public BaseScript? Self;
    public DynValue? RootFunction;
    public DynValue? RootCoroutine;
    public DynValue AsyncFunctionArguments = DynValue.Nil;

    public Action? CallbackAfterSuccessfulExecution;
    public Action? CallbackAfterFailedExecution;

    public bool ErrorOnReexecution = false;
    public string? ErrorOnReexecutionDetails = null;

    private string? associatedCode;

    public ScriptSchedulerTask(BaseScript? self, string code)
    {
        Self = self;
        associatedCode = code;
    }
    public ScriptSchedulerTask(BaseScript? self, DynValue function)
    {
        Self = self;
        RootFunction = function;
    }

    public override SchedulerTaskResult Execute()
    {
        Debug.Assert(Identity != null);

        if (!GameScheduler.GameManager.ScriptsRunning)
            return SchedulerTaskResult.NotCompleted;

        ScriptContext scriptContext = GameScheduler.GameManager.RootModel.GetService<ScriptContext>();
        MoonSharp.Interpreter.Script script = scriptContext.GetLuaStateFor(Identity);

        try
        {
            if (RootFunction == null && associatedCode != null)
            {
                if (Self != null)
                    RootFunction = script.LoadString(associatedCode, Self.LocalEnvironment, Self.GetFullName());
                else
                    RootFunction = script.LoadString(associatedCode, scriptContext.CreateNewEphemeralLocalEnvironment(), DebugName);
            }
            if (RootCoroutine == null)
                RootCoroutine = script.CreateCoroutine(RootFunction);
            
            if (RootCoroutine.Coroutine.Type != Coroutine.CoroutineType.ClrCallback)
                RootCoroutine.Coroutine.AutoYieldCounter = -1;

            lock (this)
            {
                if (ErrorOnReexecution && ErrorOnReexecutionDetails != null)
                    throw new Exception(ErrorOnReexecutionDetails);
                if (RootCoroutine.Coroutine.Type != Coroutine.CoroutineType.ClrCallback)
                    AsyncFunctionArguments = RootCoroutine.Coroutine.Resume(AsyncFunctionArguments);
                else
                    AsyncFunctionArguments = RootCoroutine.Coroutine.Resume((ScriptExecutionContext)null!, AsyncFunctionArguments);
            }
            if (RootCoroutine.Coroutine.State == CoroutineState.Dead)
            {
                CallbackAfterSuccessfulExecution?.Invoke();
                return SchedulerTaskResult.CompletedSuccess;
            }

            return SchedulerTaskResult.NotCompleted;
        }
        catch (SyntaxErrorException syntaxError)
        {
            Trace.TraceError("Script syntax error: " + syntaxError.Message);
            Trace.TraceError("\tat " + (Self != null ? Self.GetFullName() : "unknown script") + ", line: " + syntaxError.Token.ToLine + ":" + syntaxError.Token.ToCol);
            CallbackAfterFailedExecution?.Invoke();
            return SchedulerTaskResult.CompletedFailed;
        }
        catch (ScriptRuntimeException runtimeError)
        {
            Trace.TraceError("Script error: " + runtimeError.Message);
            for (int i = 0; i < runtimeError.CallStack.Count; i++)
            {
                WatchItem watchItem = runtimeError.CallStack[i];
                SourceCode code = script.GetSourceCode(watchItem.Location.SourceIdx);
                Trace.TraceError("\tat " + code.Name + ":" + (watchItem.Name ?? "<root>") + ":" + watchItem.Location.ToLine + ":" + watchItem.Location.ToChar);
            }
            CallbackAfterFailedExecution?.Invoke();
            return SchedulerTaskResult.CompletedFailed;
        }
        catch (Exception otherError)
        {
            Trace.TraceError("Script error: " + otherError.Message);
            if (RootCoroutine != null)
            {
                WatchItem[] stacktrace = RootCoroutine.Coroutine.GetStackTrace(0);
                for (int i = 0; i < stacktrace.Length; i++)
                {
                    WatchItem watchItem = stacktrace[i];
                    SourceCode code = script.GetSourceCode(watchItem.Location.SourceIdx);
                    Trace.TraceError("\tat " + code.Name + ":" + (watchItem.Name ?? "<root>") + ":" + watchItem.Location.ToLine + ":" + watchItem.Location.ToChar);
                }
            }
            CallbackAfterFailedExecution?.Invoke();
            return SchedulerTaskResult.CompletedFailed;
        }
    }
}