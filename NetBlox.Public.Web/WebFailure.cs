using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace NetBlox.Public.Web;

public static class WebFailure
{
    public static bool MaintenanceMode;

    [DoesNotReturn]
    public static void FailImmediatelyDueToSetupProblem(string setupProblemDescription)
    {
        Trace.TraceError("NetBlox Public Service has to shutdown due to misconfiguration on your part, explanation: " + setupProblemDescription);
        Trace.TraceError("Fix the issue and restart the server");
        Environment.Exit(1);
    }
    public static void SetupWarning_DefaultCookiePrivateKey()
    {
        Trace.TraceWarning(
            "PLEASE PLEASE PLEASE replace the key once you're going to open your Public Service instance to the, you know, public. " +
            "If you don't do that people will be able to just forge any authentication cookies and impersonate anyone they want.");
        Trace.TraceWarning(
            "The default private key is not private and is supposed to be used only if you're toying around or developing in controlled " +
            "environments.");
    }
}