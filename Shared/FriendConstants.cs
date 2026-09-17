using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Shared;

public class FriendConstants
{
    public const int FRIEND_TYPE_LIST = 1;
    public const int FRIEND_TYPE_RECEIVE = 2;
    public const int FRIEND_TYPE_SEND = 3;
    public const int FRIEND_TYPE_INVITE = 4;

    public const int DELETE_TYPE_REMOVE = 1;
    public const int DELETE_TYPE_REFUSE = 2;
    public const int DELETE_TYPE_CANCEL = 3;

    public const int FRIEND_REP_FREE_USE = 0;
    public const int FRIEND_REP_PAY_USE = 1;
    public const int FRIEND_REP_CANNOT_USE = 2;
}
