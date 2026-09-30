using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Auth.Data;

public class SignInRequest
{
    public int ProviderType { get; set; }
    public int OtherUserID { get; set; }
    public string AccessToken { get; set; } = string.Empty;
}
