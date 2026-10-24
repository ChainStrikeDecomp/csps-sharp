using CSPS.Chat.Data;
using CSPS.Chat.Data.DBO;
using CSPS.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Handler;

public class WhisperTimestampHandler
{
    public static WhisperTimestamp GetWhisperTimestamps(WhisperTimestampRequest request, ChatToken token)
    {
        var provider = ChainStrikeConfigManager.Provider;

        if (token.User_Id != request.ChannelUserID) throw new Exception($"Couldn't match token user to requested user {request.ChannelUserID}.");

        var result = new WhisperTimestamp() { Info = new() };

        var whispers = provider.ExecuteQuery<ChatWhisperHistoryInfo>(@$"
SELECT chat_whisper_history.*, COUNT(chat_whisper_messages.message_id) AS message_count
FROM chat_whisper_history
INNER JOIN chat_whisper_messages ON chat_whisper_history.sender = chat_whisper_messages.sender AND chat_whisper_history.receiver = chat_whisper_messages.receiver
WHERE chat_whisper_messages.send_timestamp > chat_whisper_history.last_read_timestamp
AND chat_whisper_history.receiver = {provider.Parameter}
GROUP BY chat_whisper_messages.sender", token.User_Id);

        foreach(var whisper in whispers)
        {
            result.Info.Add(new()
            {
                OtherUserId = whisper.Sender,
                ReadTimestamp = whisper.LastReadTimestamp,
                LastTimestamp = whisper.LastSendTimestamp,
                MessageCount = whisper.MessageCount,
                DelTimestamp = 0
            });
        }

        return result;
    }
}
