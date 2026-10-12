using CSPS.Chat.Data;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Response;

public class UserInfoListResponsePacket : AbstractResponsePacket
{
    public override int Length { get; set; } = 24;
    public override PACKET_ID Type { get; } = PACKET_ID.USER_INFO_LIST_RES;

    private List<ChatUserInfo> users;

    public UserInfoListResponsePacket(List<ChatUserInfo> users)
    {
        this.users = users;
        this.Length = 8 + (12 * users.Count);
    }

    public override string ToString(PlayerContext ctx) => $"UserInfoList(User: {ctx.nickname}, Count: {users.Count})";

    public override byte[] WriteData(PlayerContext ctx)
    {
        var result = base.WriteData(ctx);

        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[4..], 0);

        int offset = 8;
        foreach(var user in users)
        {
            BinaryPrimitives.WriteInt64BigEndian(result.AsSpan()[offset..], user.UserId);
            BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[(offset+8)..], user.ChannelId);

            offset += 12;
        }

        return result;
    }
}
