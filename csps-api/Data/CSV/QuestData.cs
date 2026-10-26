using CSPS.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class QuestData
{
    public int id;
    public int group; // for training only.
    public UnlockType unlockType;
    public int unlockRequirement;
    public int type;
    public int conditionMode;
    public int conditionType;
    public int conditionValue;
    public int rewardId;

    public enum UnlockType
    {
        CLEAR_STAGE = 102,
        PLAYER_LEVEL = 129,
        CLEAR_PREV = 1,
        ALWAYS = 0
    }

    public async Task<bool> IsOpen(long userID, AbstractDataProvider provider)
    {
        switch(unlockType)
        {
            case UnlockType.ALWAYS:
            default:
                return true;
            case UnlockType.CLEAR_STAGE:
                if (unlockRequirement == 0) return true;
                return await DungeonManager.GetStageClearInfoByUserID(userID, unlockRequirement, provider) != null;
            case UnlockType.CLEAR_PREV:
                if (unlockRequirement == 0) return true;
                var progress = await QuestManager.GetQuestProgress(userID, unlockRequirement, provider);
                if (progress == null) return false;
                var target = QuestManager.GetQuests(questID: progress.ID).FirstOrDefault();
                if (target == null) return false;
                return progress.Progress >= target.conditionValue;
            case UnlockType.PLAYER_LEVEL:
                if (unlockRequirement == 0) return true;
                return (await UserManager.GetGameUserByUserID(userID, provider)).Level >= unlockRequirement;
        }
    }
}
