using CSPS.Data.Game;
using Newtonsoft.Json;

namespace CSPS.Chat;

public class ChatNotify
{
    public string Message { get; set; }
    public CHAT_TYPE ChatType { get; set; }
    public int LangCode { get; set; }
    public string Nickname { get; set; }
    [JsonProperty("userId")]
    public long UserID { get; set; }
    [JsonProperty("acquireType")]
    public CHAT_ACQUIRE_TYPE AcquireType { get; set; }

    public int? CharGrade { get; set; } = null;
    public CharacterObj? CharObj { get; set; } = null;
    public EquipmentObj? EquipmentObj { get; set; } = null;
    public int? StageID { get; set; } = null;
    public long? WhisperID { get; set; } = null;
}
