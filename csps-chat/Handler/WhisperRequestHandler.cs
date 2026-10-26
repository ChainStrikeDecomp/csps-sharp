using CSPS.Chat.Data;
using CSPS.Chat.Data.DBO;
using CSPS.Data.DBO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Handler;

public class WhisperRequestHandler
{
    public static async Task<long> WriteWhisper(long sender, long receiver, ChatMessage message)
    {
        var messageData = JsonConvert.SerializeObject(message, ChainStrikeConfigManager.Serializer);
        var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(messageData));

        // add the message to the whisper table
        var provider = ChainStrikeConfigManager.Provider;
        var timestamp = (DateTime.UtcNow - DateTime.UnixEpoch).Ticks;
        await provider.Insert("chat_whisper_messages", new ChatWhisperMessageContent()
        {
            Sender = sender,
            Receiver = receiver,
            SendTimestamp = timestamp,
            Message = encoded
        }, new[] { "message_id" });

        // update send_timestamp on the history table
        var history = await provider.ExecuteQuery<DBCount>($"SELECT COUNT(*) AS count FROM chat_whisper_history WHERE sender = {provider.Parameter} AND receiver = {provider.Parameter}", sender, receiver);
        if (history[0].Count == 0)
        {
            await provider.Insert("chat_whisper_history", new ChatWhisperHistoryInfo()
            {
                Sender = sender,
                Receiver = receiver,
                LastReadTimestamp = 0,
                LastSendTimestamp = timestamp
            }, new[] { "message_count" });
        }
        else
        {
            await provider.ExecuteQueryNoResult($"UPDATE chat_whisper_history SET last_send_timestamp = {provider.Parameter} WHERE sender = {provider.Parameter} AND receiver = {provider.Parameter}", timestamp, sender, receiver);
        }

        // update read_timestamp in reverse direction.
        history = await provider.ExecuteQuery<DBCount>($"SELECT COUNT(*) AS count FROM chat_whisper_history WHERE receiver = {provider.Parameter} AND sender = {provider.Parameter}", sender, receiver);
        if (history[0].Count == 0)
        {
            await provider.Insert("chat_whisper_history", new ChatWhisperHistoryInfo()
            {
                Sender = receiver,
                Receiver = sender,
                LastReadTimestamp = timestamp,
                LastSendTimestamp = 0
            }, new[] { "message_count" });
        }
        else
        {
            await provider.ExecuteQueryNoResult($"UPDATE chat_whisper_history SET last_read_timestamp = {provider.Parameter} WHERE receiver = {provider.Parameter} AND sender = {provider.Parameter}", timestamp, sender, receiver);
        }

        return timestamp;
    }
}
