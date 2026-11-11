using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Shared;

public class QuestConstants
{
    public const int QUEST_TYPE_MAIN = 1;
    public const int QUEST_TYPE_ACHIEVEMENT = 2;
    public const int QUEST_TYPE_DAILY = 3;
    public const int QUEST_TYPE_TRAINING_MISSION = 4;

    public const int QUEST_CONDITION_ENTER_STAGE = 101; // Condition Type = stage ID (3000 only)
    public const int QUEST_CONDITION_CLEAR_STAGE = 102; // Condition Type = stage number (or 0 for ALL)
    public const int QUEST_CONDITION_DEFEAT_MONSTERS = 103;
    public const int QUEST_CONDITION_SUMMON_GUARDIAN = 104; // Condition Type = summon ID (or 0 for ALL)
    public const int QUEST_CONDITION_ENCHANT_GUARDIAN = 105;
    public const int QUEST_CONDITION_EVOLVE_GUARDIAN = 106;
    public const int QUEST_CONDITION_AWAKEN_GUARDIAN = 107;
    public const int QUEST_CONDITION_GUARDIAN_MAX_LEVEL = 108; // Condition Type = Star Rarity
    public const int QUEST_CONDITION_PINCER_ATTACK = 110;
    public const int QUEST_CONDITION_EQUIP_EQUIPMENT = 111;
    public const int QUEST_CONDITION_ENCHANT_EQUIPMENT = 112;
    public const int QUEST_CONDITION_FAIL_ENCHANT_EQUIPMENT = 113;
    public const int QUEST_CONDITION_ENCHANT_EQUIPMENT_TARGET = 114; // Condition Type = Target Level
    public const int QUEST_CONDITION_DISASSEMBLE_EQUIPMENT = 115;
    public const int QUEST_CONDITION_EQUIPMENT_SET_EFFECT = 116; // Condition Type = Set ID
    public const int QUEST_CONDITION_DAILY_LOGIN = 117;
    public const int QUEST_CONDITION_USE_SHOES = 118;
    public const int QUEST_CONDITION_COLLECT_DAILY_CHALLENGE_REWARD = 121;
    public const int QUEST_CONDITION_WIN_WITHOUT_DEAD_ALLIES = 124;
    public const int QUEST_CONDITION_CLEAR_PROMOTION_BATTLE = 125;
    public const int QUEST_CONDITION_CONSECUTIVE_PROMOTION_BATTLE_WINS = 126;
    public const int QUEST_CONDITION_REAL_TIME_PVP_WIN = 127;
    public const int QUEST_CONDITION_USER_LEVEL = 129; // Condition = target level
    public const int QUEST_CONDITION_USE_GOLD = 130;
    public const int QUEST_CONDITION_USE_MOONSTONES = 131;
    public const int QUEST_CONDITION_RANK_S = 133; // Condition Type = always 1
    public const int QUEST_CONDITION_CLEAR_CHAPTER_QUESTS = 134; // Condition Type = chapter number
    public const int QUEST_CONDITION_SEND_FP = 135;
    public const int QUEST_CONDITION_USE_FRIEND_GUARDIAN = 136;
    public const int QUEST_CONDITION_CLEAR_CRONOUS = 138; // Condition Type = Floor Number
    public const int QUEST_CONDITION_CLEAR_CHAPTER_TYPE = 139; // Condition Type = ChapterType
    public const int QUEST_CONDITION_CRITICAL = 140;
    public const int QUEST_CONDITION_USE_AP = 141;
    public const int QUEST_CONDITION_DESTROY_GIMMICK = 142;
    public const int QUEST_CONDITION_USE_GUARDIAN_SKILL = 143;
    public const int QUEST_CONDITION_REACH_MAX_DAMAGE = 144; // Condition Type = damage threshold
    public const int QUEST_CONDITION_ACCUMULATED_DAMAGE = 145;
    public const int QUEST_CONDITION_ARENA_RANK = 146; // Condition Type = rank ID
    public const int QUEST_CONDITION_ACQUIRE_ULTIMATE_EQUIPMENT = 147;
    public const int QUEST_CONDITION_TRANSCEND_GUARDIAN = 151; // Condition Type = direction ID
    public const int QUEST_CONDITION_JOIN_GUILD = 152;
    public const int QUEST_CONDITION_CREATE_GUILD = 153;
    public const int QUEST_CONDITION_FIND_SECRET_ROOM = 154;
    public const int QUEST_CONDITION_PROMOTION_BATTLE_RANK = 155; // Condition Type = rank ID
    public const int QUEST_CONDITION_DEFEAT_GUARDIAN = 156;
    public const int QUEST_CONDITION_GUARDIAN_STORY = 158;
    public const int QUEST_CONDITION_OWN_GUARDIANS = 159;
    public const int QUEST_CONDITION_SEND_FRIEND_REQUEST = 160;
    public const int QUEST_CONDITION_RECEIVE_FP = 161;
    public const int QUEST_CONDITION_CRAFT_RELIC = 162;
    public const int QUEST_CONDITION_CRAFT_STONE = 163;
    public const int QUEST_CONDITION_CRAFT_DIRECTION_STONE = 164; // Condition Type = item ID
    public const int QUEST_CONDITION_OPEN_RELIC = 165; // Condition Type = relic slot
    public const int QUEST_CONDITION_ACQUIRE_GP = 166;
    public const int QUEST_CONDITION_ACQUIRE_ANCIENT_RUNE_PIECES = 167;
    public const int QUEST_CONDITION_PURCHASE_SHOP = 168; // Condition Type = shop ID
    public const int QUEST_CONDITION_PURCHASE_MAGIC_SHOP = 171;
    public const int QUEST_CONDITION_SUMMON_5_STAR_GUARDIAN = 172;
    public const int QUEST_CONDITION_ACQUIRE_EQUIPMENT = 178;
    public const int QUEST_CONDITION_CLEAR_SECRET_ROOM = 179;
    public const int QUEST_CONDITION_CLEAR_GROUP = 180; // Condition Type = ???
    public const int QUEST_CONDITION_TRANSCEND_RELIC = 181;
    public const int QUEST_CONDITION_CRAFT_EQUIPMENT = 182;
    public const int QUEST_CONDITION_PLACE_GUARDIANS_IN_LOBBY = 183; // Condition Type = Placement Count
    public const int QUEST_CONDITION_GUARDIAN_EXP_POTION_LEVEL_UP = 185; // Condition Type = Item ID
    public const int QUEST_CONDITION_SUMMON_LEGENDARY_GUARDIAN = 186;
    public const int QUEST_CONDITION_USE_PINCER_ATTACK_WITH_5_GUARDIANS = 187;
    public const int QUEST_CONDITION_DEFEAT_BOSS_ONLY = 188;
    public const int QUEST_CONDITION_LEADER_SKILL_ACTIVE = 189;
    public const int QUEST_CONDITION_LEVEL_UP_GUARDIAN_SKILL = 190;
    public const int QUEST_CONDITION_CLEAR_ADVENTURE_DIFFICULTY = 191; // Condition Type = 1 Normal, 2 Hard, 3 Hell
    public const int QUEST_CONDITION_DEFEAT_NEXUS_AND_WIN = 194;
    public const int QUEST_CONDITION_ACQUIRE_EXP_POTIONS = 199;
    public const int QUEST_CONDITION_MEMPHIR_BREAK_DEFENSE = 200;
    public const int QUEST_CONDITION_APOLLON_PEN_DEFENSE = 201;
    public const int QUEST_CONDITION_KRAKEN_DESTROY_LEGS = 202;
    public const int QUEST_CONDITION_HYDRA_CLEANSE = 203;
    public const int QUEST_CONDITION_TRAINING_MISSION_COMPLETE = 206; // Condition Type = training tab
    public const int QUEST_CONDITION_USE_PINCER_ATTACK_IN_STAGE = 207;
    public const int QUEST_CONDITION_CLAIM_DAILY_ARENA_REWARD = 208;
    public const int QUEST_CONDITION_USE_GLORY_POINTS = 209;
    public const int QUEST_CONDITION_USE_FP = 211;
    public const int QUEST_CONDITION_SELL_EQUIPMENT = 212;
    public const int QUEST_CONDITION_CRAFT_EQUIP_OR_RELIC = 214;

    public const int QUEST_CONDITION_STORY_S_RANK = 301;

    public static List<int> BATTLE_CONDITIONS =
    [
        QUEST_CONDITION_DEFEAT_MONSTERS,
        QUEST_CONDITION_PINCER_ATTACK,
        QUEST_CONDITION_WIN_WITHOUT_DEAD_ALLIES,
        QUEST_CONDITION_CRITICAL,
        QUEST_CONDITION_USE_AP,
        QUEST_CONDITION_DESTROY_GIMMICK,
        QUEST_CONDITION_USE_GUARDIAN_SKILL,
        QUEST_CONDITION_REACH_MAX_DAMAGE,
        QUEST_CONDITION_ACCUMULATED_DAMAGE,
        QUEST_CONDITION_DEFEAT_GUARDIAN,
        QUEST_CONDITION_USE_PINCER_ATTACK_WITH_5_GUARDIANS,
        QUEST_CONDITION_DEFEAT_BOSS_ONLY,
        QUEST_CONDITION_LEADER_SKILL_ACTIVE,
        QUEST_CONDITION_DEFEAT_NEXUS_AND_WIN,
        QUEST_CONDITION_MEMPHIR_BREAK_DEFENSE,
        QUEST_CONDITION_APOLLON_PEN_DEFENSE,
        QUEST_CONDITION_KRAKEN_DESTROY_LEGS,
        QUEST_CONDITION_HYDRA_CLEANSE,
        QUEST_CONDITION_USE_PINCER_ATTACK_IN_STAGE
    ];
}
