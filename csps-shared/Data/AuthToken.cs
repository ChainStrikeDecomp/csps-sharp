using System;
using System.Text.Json;

namespace CSPS.Data
{
    public class AuthToken
    {
        public long User_Id { get; set; }
        public int Exp { get; set; }
    }

    public class GameToken
    {
        public long User_Id { get; set; }
        public int Hive_User { get; set; }
        public long Start_At { get; set; }
        public int Exp { get; set; }
    }

    public class ChatToken
    {
        public long User_Id { get; set; }
        public int Hive_User { get; set; }
        public int Exp { get; set; }
        public string Nickname { get; set; }
    }
}