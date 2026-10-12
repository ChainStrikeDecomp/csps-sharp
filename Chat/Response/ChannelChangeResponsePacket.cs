using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Response;

public class ChannelChangeResponsePacket : AbstractResponsePacket
{
    public override int Length { get; set; } = 12;
    public override PACKET_ID Type { get; } = PACKET_ID.GROUP_CHANGE_RES;

    public override string ToString(PlayerContext ctx) => $"ChannelChange(User: {ctx.nickname}, Channel: {ctx.channel})";

    public override byte[] WriteData(PlayerContext ctx)
    {
        var result = base.WriteData(ctx);

        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[4..], 1);
        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[8..], ctx.channel);

        return result;
    }
}
