using CSPS.Data.DBO;
using CSPS.Manager;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Request;

public class ChannelChangeRequestPacket : AbstractRequestPacket
{
    public int channel;

    public ChannelChangeRequestPacket(byte[] data) : base(data)
    {
        var targetChannel = BinaryPrimitives.ReadInt32BigEndian(data[16..20]);
        this.channel = targetChannel % 1000;
    }

    public override int Length { get; } = 24;
    public override PACKET_ID Type { get; } = PACKET_ID.GROUP_CHANGE_REQ;
}
