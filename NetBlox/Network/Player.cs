using System.Numerics;
using MoonSharp.Interpreter;
using NetBlox.Instances;
using NetBlox.Instances.Parts;
using NetBlox.Instances.Services;
using NetBlox.Instances.UI;
using NetBlox.Runtime;
using NetBlox.Runtime.Bridges;
using NetBlox.Structs;

namespace NetBlox.Network;

[Creatable]
[ExplorerIconIndex(12)]
public class Player : Instance
{
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public Model? Character
    { 
        get => GameManager.GameRegistry.GetLocalInstanceById(characterId) as Model;
        set
        {
            ulong newCharacterId = value != null ? value.InstanceID : 0;
            if (newCharacterId != characterId)
            {
                if (characterId != 0)
                    CharacterRemoving.Fire([DynValue.NewUserData(InstanceBridge.PushUserData(GameManager, characterId))]);
                characterId = newCharacterId;
                if (newCharacterId != 0)
                    CharacterAdded.Fire([DynValue.NewUserData(InstanceBridge.PushUserData(GameManager, newCharacterId))]);
            }
        }
    }
    public override Instance? Parent 
    {
        get => base.Parent;
        set
        {
            if (value == null)
            {
                Players? players = Parent as Players;
                if (players != null)
                    players.PlayerRemoving.Fire([DynValue.NewUserData(InstanceBridge.PushUserData(GameManager, this))]);
            }
            if (value != null)
            {
                Players? players = value as Players;
                if (players != null)
                    players.PlayerAdded.Fire([DynValue.NewUserData(InstanceBridge.PushUserData(GameManager, this))]);
            }
            base.Parent = value;
        }
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public string DisplayName { get; set; } = "";
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public long UserId => userId;
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent CharacterAdded { get; set; } = new LuaEvent();
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent CharacterRemoving { get; set; } = new LuaEvent();

    public override string ClassName => nameof(Player);

    public Vector3 CurrentCameraPosition;
    public Vector3 CurrentCameraLookAt = new Vector3(0, 0, 1);

    public InstanceID characterId;
    public long userId;
    public bool hadInitialReplication;
    public CompoundConnection? Connection;

    public Player(ulong id, GameManager gameManager) : base(id, gameManager)
    {
        EnsureWritePlayer();
    }

    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.WritePlayer)]
    public void SetUserId(long userId)
    {
        EnsureWritePlayer();
        this.userId = userId;
    }
    public void EnsureWritePlayer()
    {
        SecurityIdentity? identity = GameManager.GameScheduler.GetCurrentSecurityIdentity();

        if (identity == null)
            throw new NetworkException("Cannot manipulate a Player instance without a secutiy identity");

        if (!identity.RequireSimpleCapability(SimpleSecurityCapabilityLevel.WritePlayer))
            throw new NetworkException("Cannot manipulate a Player instance without WritePlayer capability");
    }

    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public void Kick(string message)
    {
        if (GameManager.NetworkMode == NetworkMode.Client)
        {
            if (Root.GetService<Players>().LocalPlayer == this)
            {
                Root.GetService<NetworkClient>().InitiateUnilateralDisconnect(message);
            }
            else
            {
                throw new NetworkException("Cannot kick another player from a client");
            }
        }
        else
        {
            Root.GetService<NetworkServer>().ForceDisconnectPlayerWithMessage(this, message);
        }
    }

    public void InitializeContents()
    {
        StarterGui starterGui = GameManager.RootModel.GetService<StarterGui>();
        StarterPack starterPack = GameManager.RootModel.GetService<StarterPack>();
        PlayerGui playerGui = GameManager.GameRegistry.Construct<PlayerGui>();
        playerGui.Parent = this;

        Backpack backpack = GameManager.GameRegistry.Construct<Backpack>();
        backpack.Parent = this;

        Instance[] toolChildren = starterPack.GetChildren();
        for (int i = 0; i < toolChildren.Length; i++)
            toolChildren[i].Clone()?.Parent = backpack;
        
        Instance[] guiChildren = starterGui.GetChildren();
        for (int i = 0; i < guiChildren.Length; i++)
            guiChildren[i].Clone()?.Parent = playerGui;
    }

    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public BrickColor GetPlayerColor()
    {
        return BrickColor.AllBrickColors[Math.Abs(UserId) % BrickColor.AllBrickColors.Length];
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public Mouse? GetMouse()
    {
        Players players = Root.GetService<Players>();
        UserInputService userInputService = Root.GetService<UserInputService>();

        if (GameManager.NetworkMode == NetworkMode.Server)
            throw new InvalidOperationException("Cannot use GetMouse on server!");
        if (players.LocalPlayer != this)
            throw new InvalidOperationException("Cannot use GetMouse on a Player instance that isn't the LocalPlayer!");

        return userInputService.TryGetMouse();
    }

    public void NotifyCharacterMovement(CoordinateFrame coordinateFrame)
    {
        NetworkClient? networkClient = Root.FindService<NetworkClient>();
        if (networkClient == null)
            return;
        if (Character == null)
            return;

        NetworkPacket networkPacket = NPClientCharacterUpdate.Create(Character, coordinateFrame);
    
        if (networkClient.CurrentServerConnection == null)
            return;

        networkClient.CurrentServerConnection.SendPacketUnreliable(networkPacket);
    }

    public override void Destroy()
    {
        EnsureWritePlayer();
        base.Destroy();
    }

    public override bool IsA(string className)
    {
        if (className != nameof(Player))
            return base.IsA(className);
        return true;
    }
}