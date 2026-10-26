using CSPS.Chat.Data;
using CSPS.Chat.Data.DBO;
using CSPS.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Handler;

public class WhisperHistoryHandler
{
    public static async Task<WhisperHistory> GetChatHistory(WhisperHistoryRequest request, ChatToken token)
    {
        var provider = ChainStrikeConfigManager.Provider;

        if (token.User_Id != request.ChannelUserID) throw new Exception($"Couldn't match token user to requested user {request.ChannelUserID}.");

        var result = new WhisperHistory() { Info = new() };
        var timestamp = (DateTime.UtcNow - DateTime.UnixEpoch).Ticks;

        foreach (var target in request.OtherUserIdList)
        {
            var whisperData = new WhisperInfo() { MessageList = new() };
            var messages = await provider.ExecuteQuery<ChatWhisperMessageInfo>(@$"
SELECT send_timestamp, message
FROM chat_whisper_messages
WHERE ((sender = {provider.Parameter} AND receiver = {provider.Parameter})
OR (receiver = {provider.Parameter} AND sender = {provider.Parameter}))
AND send_timestamp >= {provider.Parameter}
ORDER BY send_timestamp DESC
LIMIT {provider.Parameter}", target.OtherUserID, token.User_Id, target.OtherUserID, token.User_Id, target.BeginTimestamp, target.ShowCount);

            foreach(var message in messages)
            {
                whisperData.MessageList.Add(new()
                {
                    Type = 2,
                    Timestamp = message.SendTimestamp,
                    ChatMsg = message.Message
                });

                await provider.ExecuteQueryNoResult($"UPDATE chat_whisper_history SET last_read_timestamp = {provider.Parameter} WHERE sender = {provider.Parameter} AND receiver = {provider.Parameter}", timestamp, target.OtherUserID, token.User_Id);
            }

            whisperData.MessageList = whisperData.MessageList.OrderBy(x => x.Timestamp).ToList();

            result.Info.Add(whisperData);
        }

        return result;
    }
}
