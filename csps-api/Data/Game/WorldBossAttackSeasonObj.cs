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
    }
}