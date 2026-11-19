using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class WorldBossAttackSeasonInfo
    {
        public int Id { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
        public long IconTime { get; set; }
        public int BossId { get; set; }
        public int CurrentStep { get; set; }
        public long NextStepTime { get; set; }
        public int BossHp { get; set; }
        public int Damage { get; set; }
        public int LastUserId { get; set; }
        public int MainSeason { get; set; }
    }

    public class WorldBossBanInfo
    {
        public int Id { get; set; }
        public int BanId { get; set; }
    }
}