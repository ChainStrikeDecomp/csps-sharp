using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Game
{
    public class WorldBossAttackSeasonObj
    {
        public int Season { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
        public long IconTime { get; set; }
        public int BossId { get; set; }
        public int CurrentStep { get; set; }
        public long NextStepTime { get; set; }
        public long MaxHp { get; set; }
        public long FromDamage { get; set; }
        public long LastUserId { get; set; }
        public string LastUserNickname { get; set; }
        public List<int> BanInfo { get; set; }

        public static WorldBossAttackSeasonObj FromInfo(WorldBossAttackSeasonInfo? info)
        {
            if (info == null) return null;
            return new()
            {
                Season = info.Id,
                StartTime = info.StartTime,
                EndTime = info.EndTime,
                IconTime = info.IconTime,
                BossId = info.BossId,
                CurrentStep = (int)info.CurrentStep,
                NextStepTime = info.NextStepTime,
                MaxHp = info.BossHp,
                FromDamage = info.Damage,
                LastUserId = info.LastUserId,
                LastUserNickname = string.Empty,
                BanInfo = new()
            };
        }
    }
}