using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Request;

public class GuildChannelChangeRequestPacket : AbstractRequestPacket
{
    public int channel;

    public GuildChannelChangeRequestPacket(byte[] data) : base(data)
    {
        var targetChannel = BinaryPrimitives.ReadInt32BigEndian(data[16..20]);
        this.channel = targetChannel % 1000;
    }

    public override int Length { get; } = 20;
    public override PACKET_ID Type { get; } = PACKET_ID.GUILD_NUM_CHANGE_REQ;
}
