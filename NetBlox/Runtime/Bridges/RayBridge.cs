using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Interop;
using NetBlox.Instances.Services;
using NetBlox.Structs;

namespace NetBlox.Runtime.Bridges;

public static class RayBridge
{
    public class RayDescriptor : IUserDataDescriptor
    {
        public string Name => nameof(Ray);
        public Type Type => typeof(Ray);
        public Ray Value;
        public GameManager GameManager;

        public RayDescriptor(GameManager gm, Ray value)
        {
            Value = value;
            GameManager = gm;
        }

        public string AsString(object obj) => Value.Position.ToString() + ";" + Value.Direction.ToString();
        public DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing)
        {
            if (index.Type == DataType.String)
            {
                switch (index.String)
                {
                    case "Direction":
                        return DynValue.NewUserData(Vector3Bridge.PushUserData(GameManager, Value.Direction));
                    case "Origin":
                        return DynValue.NewUserData(Vector3Bridge.PushUserData(GameManager, Value.Position));
                    case "Unit":
                    case "unit":
                        return DynValue.NewUserData(PushUserData(GameManager, Value.Unit));
                }
            }

            throw new ScriptRuntimeException("No such property for Ray: " + index.ToString());
        }
        public bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing)
        {
            if (index.Type == DataType.String)
            {
                switch (index.String)
                {
                    case "Direction":
                    case "Origin":
                    case "Unit":
                    case "unit":
                        throw new ScriptRuntimeException(index.ToString() + "read-only");
                }
            }

            throw new ScriptRuntimeException("No such property for Ray: " + index.ToString());
        }
        public bool IsTypeCompatible(Type type, object obj) => false;
        public DynValue MetaIndex(Script script, object obj, string metaname)
        {
            if (metaname == "__metatable")
                return DynValue.NewString("Locked");
            else if (metaname == "__add")
            {
                throw new ScriptRuntimeException("Cannot add Ray");
            }
            else if (metaname == "__sub")
            {
                throw new ScriptRuntimeException("Cannot subtract Ray");
            }
            else if (metaname == "__mul")
            {
                throw new ScriptRuntimeException("Cannot multiply Ray");
            }
            else if (metaname == "__div")
            {
                throw new ScriptRuntimeException("Cannot divide Ray");
            }
            else if (metaname == "__eq")
            {
                return DynValue.NewCallback(delegate (ScriptExecutionContext executionContext, CallbackArguments args)
                {
                    DynValue dynValue = args[1];
                    if (dynValue.Type != DataType.UserData)
                        return DynValue.False;
                    if (dynValue.UserData.Object is not RayDescriptor udimd)
                        return DynValue.False;
                    if (udimd.Value == Value)
                        return DynValue.True;
                    return DynValue.False;
                });
            }
            return DynValue.Nil;
        }
    }

    public static void Setup(GameManager gameManager)
    {
        ScriptContext scriptContext = gameManager.RootModel.GetService<ScriptContext>();
        SecurityIdentity securityIdentity = gameManager.GameScheduler.GetCurrentSecurityIdentity()!;
        Table Raymodule = scriptContext.AllocateTableInRegistry(nameof(RayBridge), out bool isNew);
        Script script = scriptContext.GetLuaStateFor(securityIdentity);

        if (isNew)
        {
            Table Raymeta = scriptContext.AllocateTableInRegistry(nameof(RayBridge) + "_meta", out _);
            Raymeta.Frozen = false;
            Raymeta["__index"] = Raymeta;
            Raymeta["__metatable"] = "Locked";
            Raymeta["new"] = DynValue.NewCallback(delegate (ScriptExecutionContext executionContext, CallbackArguments args)
            {
                if (args.Count == 2)
                {
                    UserData origin = args[0].CheckType("Ray.new", DataType.UserData).UserData;
                    UserData direct = args[1].CheckType("Ray.new", DataType.UserData).UserData;
                    Vector3Bridge.Vector3Descriptor origind = origin.Descriptor as Vector3Bridge.Vector3Descriptor
                        ?? throw new Exception("Argument 1 must be Vector3");
                    Vector3Bridge.Vector3Descriptor directd = direct.Descriptor as Vector3Bridge.Vector3Descriptor
                        ?? throw new Exception("Argument 2 must be Vector3");

                    return DynValue.NewUserData(PushUserData(gameManager, new Ray(origind.Value, directd.Value)));
                }
                throw new ScriptRuntimeException("Ray.new requires 2 Vector3 arguments");
            });
            Raymodule.Frozen = false;
            Raymodule.MetaTable = Raymeta;

            Raymeta.Frozen = true;
            Raymodule.Frozen = true;
        }

        var ogf = script.Globals.Frozen;
        script.Globals.Frozen = false;
        script.Globals["Ray"] = Raymodule;
        script.Globals.Frozen = ogf;
    }
    public static UserData PushUserData(GameManager gameManager, Ray value)
    {
        UserData? userData = gameManager.LocalRuntimeCache.RetrieveFromCache(nameof(RayBridge), value);
        if (userData != null)
            return userData;

        var obj = new RayDescriptor(gameManager, value);
        userData = UserData.Create(obj, obj).UserData;

        gameManager.LocalRuntimeCache.PutToCache(nameof(RayBridge), value, userData);

        return userData;
    }
}