namespace CSPS.Chat.Data;

public class ChatMessage
{
    public CHAT_TYPE ChatType { get; set; }
    public string Message { get; set; } = string.Empty;
    public int LangCode { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public long WhisperID { get; set; }
}
