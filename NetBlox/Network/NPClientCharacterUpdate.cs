using System.Numerics;
using NetBlox.Instances;
using NetBlox.Instances.Parts;
using NetBlox.Instances.Services;
using NetBlox.Runtime;
using NetBlox.Structs;

namespace NetBlox.Network;

public sealed class NPClientCharacterUpdate : NetworkPacketHandler
{
    public static NetworkPacket Create(Model model, CoordinateFrame pivotCharacterTo)
    {
        using MemoryStream ms = new MemoryStream();
        using BinaryWriter bw = new BinaryWriter(ms);

        bw.Write(model.InstanceID);
        bw.Write(pivotCharacterTo.Position.X);
        bw.Write(pivotCharacterTo.Position.Y);
        bw.Write(pivotCharacterTo.Position.Z);
        bw.Write(pivotCharacterTo.Orientation.M11);
        bw.Write(pivotCharacterTo.Orientation.M12);
        bw.Write(pivotCharacterTo.Orientation.M13);
        bw.Write(pivotCharacterTo.Orientation.M21);
        bw.Write(pivotCharacterTo.Orientation.M22);
        bw.Write(pivotCharacterTo.Orientation.M23);
        bw.Write(pivotCharacterTo.Orientation.M31);
        bw.Write(pivotCharacterTo.Orientation.M32);
        bw.Write(pivotCharacterTo.Orientation.M33);

        return new NetworkPacket()
        {
            Type = (int)NetworkPacketType.NPClientCharacterUpdate,
            Payload = ms.ToArray()
        };
    }

    public override void HandleServerboundPacket(NetworkPacket networkPacket, GameManager gm, Player player)
    {
        using MemoryStream ms = new MemoryStream(networkPacket.Payload);
        using BinaryReader br = new BinaryReader(ms);

        if (player.Character == null)
            return;

        Model? model = gm.GameRegistry.GetLocalInstanceById(br.ReadUInt64()) as Model;

        if (model != player.Character)
            return;

        CoordinateFrame coordinateFrame = default;
        coordinateFrame.Position.X = br.ReadSingle();
        coordinateFrame.Position.Y = br.ReadSingle();
        coordinateFrame.Position.Z = br.ReadSingle();
        coordinateFrame.Orientation.M11 = br.ReadSingle();
        coordinateFrame.Orientation.M12 = br.ReadSingle();
        coordinateFrame.Orientation.M13 = br.ReadSingle();
        coordinateFrame.Orientation.M21 = br.ReadSingle();
        coordinateFrame.Orientation.M22 = br.ReadSingle();
        coordinateFrame.Orientation.M23 = br.ReadSingle();
        coordinateFrame.Orientation.M31 = br.ReadSingle();
        coordinateFrame.Orientation.M32 = br.ReadSingle();
        coordinateFrame.Orientation.M33 = br.ReadSingle();

        lock (player.Character.DefferedPivotTo_NonReplicating_Lock)
            player.Character.DefferedPivotTo_NonReplicating = coordinateFrame;

        Players players = gm.RootModel.GetService<Players>();

        using RentedSpan<Instance?> instances = players.GetChildren_Fast();

        for (int i = 0; i < instances.Values.Length; i++)
        {
            if (instances.Values[i] is not Player otherPlayer)
                continue;
            if (otherPlayer == player)
                continue;
            
            otherPlayer.Connection?.SendPacketReliable(networkPacket);
        }
    }
    public override void HandleClientboundPacket(NetworkPacket networkPacket, GameManager gm, CompoundConnection connection)
    {
        using MemoryStream ms = new MemoryStream(networkPacket.Payload);
        using BinaryReader br = new BinaryReader(ms);

        Model? model = gm.GameRegistry.GetLocalInstanceById(br.ReadUInt64()) as Model;

        if (model == null)
            return;

        CoordinateFrame coordinateFrame = default;
        coordinateFrame.Position.X = br.ReadSingle();
        coordinateFrame.Position.Y = br.ReadSingle();
        coordinateFrame.Position.Z = br.ReadSingle();
        coordinateFrame.Orientation.M11 = br.ReadSingle();
        coordinateFrame.Orientation.M12 = br.ReadSingle();
        coordinateFrame.Orientation.M13 = br.ReadSingle();
        coordinateFrame.Orientation.M21 = br.ReadSingle();
        coordinateFrame.Orientation.M22 = br.ReadSingle();
        coordinateFrame.Orientation.M23 = br.ReadSingle();
        coordinateFrame.Orientation.M31 = br.ReadSingle();
        coordinateFrame.Orientation.M32 = br.ReadSingle();
        coordinateFrame.Orientation.M33 = br.ReadSingle();

        lock (model.DefferedPivotTo_NonReplicating_Lock)
            model.DefferedPivotTo_NonReplicating = coordinateFrame;
    }
}