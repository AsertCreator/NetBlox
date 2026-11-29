using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using System.Text;
using System.Xml.Serialization;
using NetBlox.Instances;
using NetBlox.Instances.Parts;
using NetBlox.Instances.Services;
using NetBlox.Instances.Services.Internal;
using NetBlox.Runtime;

namespace NetBlox.Network;

[Service]
[NotReplicated]
[ExplorerIconIndex(15)]
public class NetworkServer : Instance
{
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxScript)]
    public int FirstMessageTimeout { get; set; }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxScript)]
    public int MaxPhysicsUpdatesOverNetworkPerPacket { get; set; } = 150;
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxScript)]
    public int MaxPlayerCount { get; set; } = 10;
    public IPEndPoint? EndPoint => TcpListener == null ? null : TcpListener.LocalEndpoint as IPEndPoint;

    public override string ClassName => nameof(NetworkServer);

    public const ulong NETWORK_CONSTANT_ID = 21;

    public new ReplicationAgent ReplicationAgent;
    public Dictionary<int, RemoteFunctionAwaiterItem> RemoteFunctionAwaiterItems = [];

    private TcpListener? TcpListener;
    private bool hadStarted = false;
    private List<BasePartPhysicsUpdateItem> updateItems = [];

    public record struct BasePartPhysicsUpdateItem(BasePart bp)
    {
        public BasePart Target = bp;
        public Vector3 NewPosition = bp.Position;
        public Quaternion NewOrientation = bp.QuaternionRotation;
        public Vector3 NewLinearVelocity = bp.Velocity;
        public Vector3 NewAngularVelocity = bp.AngularVelocity;
    }

    public enum CreateTicketMode
    {
        Localhost, LAN, Public
    }

    public NetworkServer(ulong id, GameManager gameManager) : base(NETWORK_CONSTANT_ID, gameManager)
    {
        ReplicationAgent = new ReplicationAgent(gameManager);
    }

    public void ReportInvalidPacket(NetworkPacket packet, Player player)
    {
        ForceDisconnectPlayerWithMessage(player, "Invalid packet type " + packet.Type);
    }
    public void ReportVersionMismatch(NPServerboundHandshake.Entity packet, Player player)
    {
        if (packet.ProtocolVersion < NetworkPacketHandler.PROTOCOL_VERSION)
        {
            ForceDisconnectPlayerWithMessage(player, "Outdated client protocol version " +
                "(" + packet.ProtocolVersion + " < " + NetworkPacketHandler.PROTOCOL_VERSION + ")");
        }
        else
        {
            ForceDisconnectPlayerWithMessage(player, "Outdated server protocol version " +
                "(" + packet.ProtocolVersion + " > " + NetworkPacketHandler.PROTOCOL_VERSION + ")");
        }
    }

    public void AddBroadcastPhysicsUpdate(BasePart basePart)
    {
        BasePartPhysicsUpdateItem item = new BasePartPhysicsUpdateItem(basePart);
        updateItems.Add(item);
    }
    public void CommitBroadcastPhysicsUpdates()
    {
        Span<BasePartPhysicsUpdateItem> physicsUpdates = updateItems.ToArray().AsSpan();
        for (int i = 0; i < updateItems.Count; i += MaxPhysicsUpdatesOverNetworkPerPacket)
        {
            NetworkPacket packet = NPPhysicsUpdate.Create(physicsUpdates[i..(i + Math.Min(updateItems.Count - i, MaxPhysicsUpdatesOverNetworkPerPacket))]);
            SendBroadcastNetworkPacketUnreliable(packet);
        }
        updateItems.Clear();
    }

    public void SendBroadcastNetworkPacketReliable(NetworkPacket networkPacket)
    {
        Players players = Root.GetService<Players>();
        Instance[] allPlayers = players.GetChildren();
        for (int i = 0; i < allPlayers.Length; i++)
        {
            Player? player = allPlayers[i] as Player;
            if (player == null)
                continue;
            
            player.Connection?.SendPacketReliable(networkPacket);
        }
    }
    public void SendBroadcastNetworkPacketUnreliable(NetworkPacket networkPacket)
    {
        Players players = Root.GetService<Players>();
        Instance[] allPlayers = players.GetChildren();
        for (int i = 0; i < allPlayers.Length; i++)
        {
            Player? player = allPlayers[i] as Player;
            if (player == null)
                continue;
            
            player.Connection?.SendPacketUnreliable(networkPacket);
        }
    }

    public void ForceDisconnectPlayerWithMessage(Player player, string message)
    {
        if (player.Connection == null)
            return;

        NetworkPacket networkPacket = NPKick.Create(message);
        player.Connection.SendPacketReliable(networkPacket);
        
        GameSchedulerTask gameSchedulerTask = GameManager.GameScheduler.Schedule("Connection Destroyer", GameScheduler.SchedulerPhase.Network, _ =>
        {
            Trace.TraceInformation("Kicking player " + player.Name + ": " + message);
            player.Connection.Disconnect();
            player.Connection = null;
            return SchedulerTaskResult.CompletedSuccess;
        });
        gameSchedulerTask.WaitingTimeTarget = GameManager.TimestampInTheFuture(TimeSpan.FromSeconds(1));
    }

    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxScript)]
    public string CreateServerTicket(CreateTicketMode mode)
    {
        if (GameManager.AccessFlags.HasFlag(AccessFlags.DisableNetworking))
            throw new InvalidOperationException("Cannot use CreateServerTicket due to a policy");
        if (TcpListener == null)
            throw new InvalidOperationException("Server has no listener yet");

        PlatformService platformService = Root.GetService<PlatformService>();

        IPEndPoint? iPEndPoint = TcpListener.LocalEndpoint as IPEndPoint;

        if (iPEndPoint == null)
            throw new InvalidOperationException("Server has no bound address yet");

        if (mode == CreateTicketMode.Public)
        {
            iPEndPoint.Address = IPAddress.Parse(platformService.GetIPv4Public());
        }
        else if (mode == CreateTicketMode.LAN)
        {
            iPEndPoint.Address = IPAddress.Parse(platformService.GetIPv4LANOnly());
        }
        else if (mode == CreateTicketMode.Localhost)
        {
            iPEndPoint.Address = IPAddress.Loopback;
        }
            
        NetworkClient.TicketData ticketData = new NetworkClient.TicketData()
        {
            ServerIP = iPEndPoint.Address.MapToIPv4().ToString(),
            ServerPort = iPEndPoint.Port,
            ServerParameters = ""
        };

        XmlSerializer xmlSerializer = new XmlSerializer(typeof(NetworkClient.TicketData));
        using StringWriter stringWriter = new StringWriter();

        xmlSerializer.Serialize(stringWriter, ticketData);

        return Convert.ToBase64String(Encoding.UTF8.GetBytes(stringWriter.ToString()));
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxScript)]
    public void StartServer(string endpointstring)
    {
        if (GameManager.AccessFlags.HasFlag(AccessFlags.DisableNetworking))
            throw new InvalidOperationException("Cannot use StartServer due to a policy");

        IPEndPoint iPEndPoint = IPEndPoint.Parse(endpointstring);
        Start(iPEndPoint);
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxScript)]
    public void StopServer()
    {
        if (GameManager.AccessFlags.HasFlag(AccessFlags.DisableNetworking))
            throw new InvalidOperationException("Cannot use StopServer due to a policy");

        if (!hadStarted)
            throw new NetworkException("Cannot stop a stopped NetworkServer");

        hadStarted = false;
        
        Debug.Assert(TcpListener != null);

        Trace.TraceInformation("Stopping NetworkServer - disconnecting everyone");

        Instance[] instances = GetChildren();

        for (int i = 0; i < instances.Length; i++)
        {
            Player? player = instances[i] as Player;
            if (player == null)
                continue;
            player.Kick("Server is closing");
        }

        ClearAllChildren();

        Trace.TraceInformation("Stopping NetworkServer - stopping TcpListener");

        TcpListener.Stop();
        TcpListener.Dispose();
        TcpListener = null;

        GameManager.TryGetEventForId(GameEvent.EVENT_NETWORKSERVER_STOPPED)?.Fire();
    }

    public void Start(IPEndPoint at)
    {
        if (GameManager.AccessFlags.HasFlag(AccessFlags.DisableNetworking))
            throw new InvalidOperationException("Cannot start a NetworkServer due to a policy");

        if (hadStarted)
            throw new NetworkException("Cannot start a NetworkServer a second time");
        
        hadStarted = true;
        TcpListener = new TcpListener(at);

        TcpListener.Start();
        TcpListener.BeginAcceptTcpClient(HandleNewTcpClient_Early, null);

        Trace.TraceInformation("Started NetworkServer, listening at port " + at.Port);

        GameManager.TryGetEventForId(GameEvent.EVENT_NETWORKSERVER_STARTED)?.Fire();

        GameSchedulerTask task = GameManager.GameScheduler.Schedule("Server Loop", GameScheduler.SchedulerPhase.Network, DoServerLoop);
        task.Identity = SecurityIdentity.SI_EngineNetworker;
    }

    private SchedulerTaskResult DoServerLoop(GameSchedulerTask task)
    {
        if (GameManager.AccessFlags.HasFlag(AccessFlags.DisableNetworking))
            throw new InvalidOperationException("Cannot run a NetworkServer due to a policy");

        try
        {
            if (GameManager.ShuttingDown)
                return SchedulerTaskResult.CompletedSuccess;

            Players players = Root.GetService<Players>();
            using RentedSpan<Instance?> rented = players.GetChildren_Fast();

            bool hasAnyPlayers = false;

            for (int i = 0; i < rented.Values.Length; i++)
            {
                Player? player = rented.Values[i] as Player;
                if (player == null)
                    continue;

                hasAnyPlayers = true;
            }

            if (!hasAnyPlayers)
            {
                ReplicationAgent.ForceFlushDeltaBuffer();
                return SchedulerTaskResult.NotCompleted;
            }

            byte[] frame = ReplicationAgent.CommitDeltaReplication();
            NPRespondDeltaReplication.Entity entity = default;

            entity.Flags = 0;
            entity.Payload = frame;

            NetworkPacket deltaPacket = NPRespondDeltaReplication.Create(entity);

            for (int i = 0; i < rented.Values.Length; i++)
            {
                Player? player = rented.Values[i] as Player;
                if (player == null)
                    continue;

                if (player.hadInitialReplication)
                    player.Connection?.SendPacketReliable(deltaPacket);
            }        
            
            return SchedulerTaskResult.NotCompleted;
        }
        finally
        {
            int networkFps = 60;
            if (GameManager.GameRenderer != null)
                networkFps = GameManager.GameRenderer.PreferredFPS;
            task.WaitingTimeTarget = GameManager.TimestampInTheFuture(TimeSpan.FromMilliseconds(1000f / networkFps));
        }
    }

    private void HandleNewTcpClient_Early(IAsyncResult asyncResult)
    {
        if (!hadStarted || TcpListener == null)
        {
            Trace.TraceWarning("HandleNewTcpClient: TcpListener is null, not accepting a new client");
            return;
        }

        TcpClient tcpClient = TcpListener.EndAcceptTcpClient(asyncResult);
        TcpListener.BeginAcceptTcpClient(HandleNewTcpClient_Early, null);

        GameSchedulerTask task = GameManager.GameScheduler.ScheduleForImmediateExecution(
            "Handle New Client", GameScheduler.SchedulerPhase.Network, HandleNewTcpClient_Late);
        task.UserData = tcpClient;
        task.Identity = SecurityIdentity.SI_EngineNetworker;
    }
    private SchedulerTaskResult HandleNewTcpClient_Late(GameSchedulerTask gameSchedulerTask)
    {
        TcpClient? tcpClient = gameSchedulerTask.UserData as TcpClient;
        Debug.Assert(tcpClient != null);

        IPEndPoint? ipEndPoint = tcpClient.Client.RemoteEndPoint as IPEndPoint;
        Debug.Assert(ipEndPoint != null);

        IPEndPoint? localipEndPoint = tcpClient.Client.LocalEndPoint as IPEndPoint;
        Debug.Assert(localipEndPoint != null);

        UdpClient udpClient = new UdpClient(0, AddressFamily.InterNetwork);

        Player player = Root.GetService<Players>().CreatePlayer(0, "");
        player.Connection = new CompoundConnection(tcpClient, udpClient);
        player.Connection.OnDisconnectedByOtherMeans += (_, _) =>
        {
            var task = GameManager.GameScheduler.ScheduleForImmediateExecution("Destroying a Disconnected Player Instance", GameScheduler.SchedulerPhase.Network, _ =>
            {
                Trace.TraceInformation("Disconnecting player " + player.Name + ": broken connection");
                player.Destroy();
                return SchedulerTaskResult.CompletedSuccess; 
            }); 
            task.Identity = SecurityIdentity.SI_EngineNetworker;
        };
        player.Connection.OnFirstMessageTimeout += (_, _) =>
        {
            var task = GameManager.GameScheduler.ScheduleForImmediateExecution("Destroying a Timeouted Player Instance", GameScheduler.SchedulerPhase.Network, _ =>
            {
                Trace.TraceInformation("Disconnecting player " + player.Name + ": timeout");
                player.Connection.Dispose();
                player.Destroy();
                return SchedulerTaskResult.CompletedSuccess; 
            }); 
            task.Identity = SecurityIdentity.SI_EngineNetworker;
        };

        // for performance received packets are not handled on the main thread, instead networkpackethandler's should create
        // their scheduler tasks when needed, for example to change the datamodel hierarchy.

        player.Connection.OnMessage += (_, message) =>
        {
            NetworkPacketHandler? packetHandler =  NetworkPacketHandler.ForPacketType(message.Type);
            if (packetHandler == null)
            {
                player.Kick("Unknown packet type = " + message.Type);
                return;
            }

            packetHandler.HandleServerboundPacket(message, GameManager, player);
        };

        player.Connection.StartReading();

        player.Connection.ResetFirstMessageTimeoutTimer(FirstMessageTimeout);

        NPUnreliableConnectionInfo.Entity entity = default;
        IPEndPoint? iPEndPoint = player.Connection.UdpClient!.Client.LocalEndPoint as IPEndPoint;

        Debug.Assert(iPEndPoint != null);

        entity.UdpPort = (ushort)iPEndPoint.Port;

        player.Connection.SendPacketReliable(NPUnreliableConnectionInfo.Create(entity));

        return SchedulerTaskResult.CompletedSuccess;
    }

    public void AddRemoteFunctionAwaiter(RemoteFunction remoteFunction, int nonce)
    {
        ScriptSchedulerTask? scriptSchedulerTask = GameManager.GameScheduler.CurrentSchedulerTask as ScriptSchedulerTask;
        if (scriptSchedulerTask == null)
            throw new InvalidOperationException("Cannot use RemoteFunction from C#");

        RemoteFunctionAwaiterItem remoteFunctionAwaiterItem = new RemoteFunctionAwaiterItem()
        {
            ScriptSchedulerTask = scriptSchedulerTask,
            Nonce = nonce,
            Function = remoteFunction
        };

        RemoteFunctionAwaiterItems[nonce] = remoteFunctionAwaiterItem;
    }

    public override void Destroy()
    {
        if (!GameManager.GameScheduler.GetCurrentSecurityIdentity()!.RequireSimpleCapability(SimpleSecurityCapabilityLevel.DestroyServices))
            return;
        if (hadStarted)
            StopServer();
        base.Destroy();
    }

    public override bool IsA(string className)
    {
        if (className != nameof(NetworkServer))
            return base.IsA(className);
        return true;
    }
}