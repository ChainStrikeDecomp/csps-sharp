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

public class UserInfoListRequestPacket : AbstractRequestPacket
{
    public List<long> userIdList = new();

    public UserInfoListRequestPacket(byte[] data) : base(data)
    {
        var count = BinaryPrimitives.ReadInt32BigEndian(data[16..20]);
        for (int offset = 0; offset < count; offset++)
        {
            var so = (offset * 8) + 20;
            var eo = (offset * 8) + 28;
            userIdList.Add(BinaryPrimitives.ReadInt64BigEndian(data[so..eo]));
        }
    }

    public override int Length { get; } = -1;
    public override PACKET_ID Type { get; } = PACKET_ID.USER_INFO_LIST_REQ;
}
