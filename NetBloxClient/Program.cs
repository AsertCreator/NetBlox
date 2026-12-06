namespace NetBlox.Server
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            if (args.Contains("-Pause"))
            {
                Console.Write("Ready whenever you are...");
                Console.Read();
            }

            if (args.Contains("-DefaultDuoHost"))
            {
                using EventWaitHandle eventWaitHandle = new EventWaitHandle(false, EventResetMode.AutoReset);
                Thread serverGameThread = new Thread(() =>
                {
                    GameManager serverGameManager = new GameManager(Network.NetworkMode.Server);
                    serverGameManager.AddConsoleArguments(["-Port", "44500", "-PlaceUrl", "rbxasset://places/CrossroadsButBetter.rbxlx", "-Verbose", "-DisableUserScripts"]);
                    if (!serverGameManager.PairedConsoleArguments.ContainsKey("PlaceUrl"))
                        serverGameManager.LoadPlaceFromDefaults(0);
                    else
                        serverGameManager.LoadPlaceFromFile(serverGameManager.PairedConsoleArguments["PlaceUrl"]);
                    serverGameManager.BeginInitializationPhase();
                    serverGameManager.BeginAlivePhase();
                    eventWaitHandle.Set();
                    serverGameManager.GameScheduler.EnterRunLoop();
                });
                serverGameThread.Start();

                eventWaitHandle.WaitOne();

                GameManager clientGameManager = new GameManager(Network.NetworkMode.Client);
                clientGameManager.AddConsoleArguments(args.Append("-Server").Append("127.0.0.1").Append("-Port").Append("44500").ToArray());
                clientGameManager.InitializeRendering();
                clientGameManager.LoadLoadingPlace();
                clientGameManager.BeginInitializationPhase();
                clientGameManager.BeginAlivePhase();
                clientGameManager.GameScheduler.EnterRunLoop();
            }
            else
            {
                GameManager gameManager = new GameManager(Network.NetworkMode.Client);
                gameManager.AddConsoleArguments(args);
                gameManager.InitializeRendering();
                gameManager.LoadLoadingPlace();
                gameManager.BeginInitializationPhase();
                gameManager.BeginAlivePhase();
                gameManager.GameScheduler.EnterRunLoop();
            }
        }
    }
}