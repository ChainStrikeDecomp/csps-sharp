using CSPS.Data.DBO;
using CSPS.Manager;
using CSPS.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class QuestProgressObj
{
    public int ID { get; set; }
    public int Type { get; set; }
    public int RewardId { get; set; }
    public int ConditionValue { get; set; }
    public long InsertTime { get; set; }

    public static List<QuestProgressObj> FromQuestInfo(List<DailyQuestCompletionInfo> quests)
    {
        return quests.Select(FromQuestInfo).ToList();
    }

    public static QuestProgressObj FromQuestInfo(DailyQuestCompletionInfo quest)
    {
        var reward = CSVManager.DailyQuests.FirstOrDefault(x => x.id == quest.QuestID);
        if (reward == null)
        {
            throw new Exception($"No quest exists with ID {quest.QuestID}");
        }

        return new()
        {
            ID = quest.QuestID,
            Type = QuestConstants.QUEST_TYPE_DAILY,
            ConditionValue = quest.Progress,
            InsertTime = quest.InsertTime,
            RewardId = quest.IsCleared ? reward.rewardId : 0
        };
    }

    public static List<QuestProgressObj> FromQuestInfo(List<QuestInfo> quests)
    {
        return quests.Select(FromQuestInfo).ToList();
    }

    public static QuestProgressObj FromQuestInfo(QuestInfo quest)
    {
        var reward = QuestManager.GetQuests(questID: quest.ID).FirstOrDefault();
        if (reward == null)
        {
            throw new Exception($"No quest exists with ID {quest.ID}");
        }

        return new()
        {
            ID = quest.ID,
            Type = quest.Type,
            ConditionValue = quest.Progress,
            InsertTime = quest.InsertTime,
            RewardId = quest.ReceivedReward ? reward.rewardId : 0
        };
    }
}
