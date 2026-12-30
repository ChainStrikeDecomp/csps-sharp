using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Shared;

public class GameConstants
{
    public const int LUCK_BONUS_PER_S_RANK = 1;
    public const int LUCK_BONUS_PER_CRONUS_NORMAL = 1;
    public const int LUCK_BONUS_PER_DUNGEON_CLEAR = 2;
    public const int LUCK_BONUS_PER_CRONUS_HARD = 2;

    public const int GAME_DATA_PVE_TICKET_INTERVAL = 200104;
    public const int GAME_DATA_PVP_TICKET_INTERVAL = 200103;

    public const int GAME_DATA_CHANGE_STAT_COST = 300701;
    public const int GAME_DATA_COSTUME_CHANGE_STAT_COST = 300702;

    public const int GAME_DATA_FLORA_BONUS_EXP = 300501;

    public const int GAME_DATA_CHAR_SLOT_COST = 300103;
    public const int GAME_DATA_EQUIP_SLOT_COST = 300612;
    public const int GAME_DATA_RELIC_SLOT_COST = 300614;
    public const int GAME_DATA_COSTUME_SLOT_COST = 300617;

    public const int GAME_DATA_CHAR_SLOT_MAX = 300102;
    public const int GAME_DATA_EQUIP_SLOT_MAX = 300610;
    public const int GAME_DATA_RELIC_SLOT_MAX = 300611;
    public const int GAME_DATA_COSTUME_SLOT_MAX = 300616;

    public const int GAME_DATA_MAGIC_SHOP_REFRESH_COST = 200200;
    public const int GAME_DATA_MAGIC_SHOP_MAX_SLOTS = 200201;

    public const int GAME_DATA_SUMMON_POINT_TOTAL = 800100;
    public const int GAME_DATA_SUMMON_POINT_REWARD = 800101;

    public const int CHAPTER_TYPE_NORMAL_BATTLE = 1;
    public const int CHAPTER_TYPE_EQUIPMENT_BATTLE = 2;
    public const int CHAPTER_TYPE_AWAKEN_MATERIAL = 3;
    public const int CHAPTER_TYPE_EVOLUTION_MATERIAL = 7;
    public const int CHAPTER_TYPE_LEGEND_MATERIAL = 15;

    public static List<int> CHAPTER_TYPE_DUNGEON = [CHAPTER_TYPE_EQUIPMENT_BATTLE, CHAPTER_TYPE_AWAKEN_MATERIAL, CHAPTER_TYPE_EVOLUTION_MATERIAL, CHAPTER_TYPE_LEGEND_MATERIAL];

    public const int STAGE_RANK_S = 3;
    public const int FLORA_GROUP_ID = 930;

    public const int PVP_WINNER_K_VALUE = 16;
    public const int PVP_LOSER_K_VALUE = 12;

    public static List<int> NEXUS_STAT_TYPES = [1, 2, 4, 5, 6, 8];

    public const int EVENT_GOODS_REWARD_ID = 10091001;

    // map our internal tracking statuses to CS statuses
    public static Dictionary<WorldBossMainStep, int> WORLD_BOSS_MAIN_STEPS = new()
    {
        { WorldBossMainStep.PREPARE, 0 },
        { WorldBossMainStep.OPEN_BOSS1, 1 },
        { WorldBossMainStep.CLOSE_BOSS1, 1 },
        { WorldBossMainStep.OPEN_BOSS2, 1 },
        { WorldBossMainStep.CLOSE_BOSS2, 1 },
        { WorldBossMainStep.OPEN_BOSS3, 1 },
        { WorldBossMainStep.CLOSE_BOSS3, 1 },
        { WorldBossMainStep.OPEN_ALLBOSS, 1 },
        { WorldBossMainStep.CLOSED, 2 },
    };

    public const int WORLD_BOSS_ATTACK_RATE = 1200;

    public const int WORLD_BOSS_DAMAGE_RANKING = 1;
    public const int WORLD_BOSS_JOIN_RANKING = 2;
    // 5 base, doubles with each purchase.
    public const int WORLD_BOSS_GOODS_PURCHASE_COST = 5;
}

public enum WorldBossMainStep
{
    PREPARE = 0,
    OPEN_BOSS1,
    CLOSE_BOSS1,
    OPEN_BOSS2,
    CLOSE_BOSS2,
    OPEN_BOSS3,
    CLOSE_BOSS3,
    OPEN_ALLBOSS,
    CLOSED
}

public enum WorldBossAttackStep
{
    CLOSING = -1,
    PREPARE = 0,
    OPEN_BOSS,
    DIE_BOSS,
    CLOSED
}

public enum WorldBossRewardState
{
    SEASON = 0,
    PENDING = 1,
    RECEIVED = 2
}

public enum WorldBossPurchaseType
{
    MAIN = 1,
    ATTACK = 2
}