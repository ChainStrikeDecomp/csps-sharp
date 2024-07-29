using System;
using System.Text.Json;

namespace CSPS.Data.DBO
{
    [Serializable]
    public class AuthToken
    {
        public int UserId { get; set; }
        public int Exp { get; set; }
    }
}