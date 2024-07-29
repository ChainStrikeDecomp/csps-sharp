using System;
using System.Text.Json;

namespace CSPS.Data.DBO
{
    public class AuthToken
    {
        public int User_Id { get; set; }
        public int Exp { get; set; }
    }
}