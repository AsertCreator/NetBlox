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
}