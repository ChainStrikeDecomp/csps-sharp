using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Shared;

public class ItemConstants
{
    public const int GOODS_CHAR = 1;
    public const int GOODS_ITEM = 2;
    public const int GOODS_EQUIPMENT = 3;
    public const int GOODS_COSTUME = 4;
    public const int GOODS_LOBBY_BG = 5;
    public const int GOODS_GOLD = 12;
    public const int GOODS_ELYON = 13;
    public const int GOODS_PVP_TICKET = 14;
    public const int GOODS_PVE_TICKET = 15;
    public const int GOODS_NORMAL_SUMMON_TICKET = 16;
    public const int GOODS_HIGH_SUMMON_TICKET = 17;
    public const int GOODS_FRIENDSHIP_POINT = 18;
    public const int GOODS_LEGEND_SUMMON_TICKET = 19;
    public const int GOODS_CHALLENGE_TICKET = 20;
    public const int GOODS_HONOR_POINT = 21;
    public const int GOODS_ROOK_SUMMON_TICKET = 22;
    public const int GOODS_BISHOP_SUMMON_TICKET = 23;
    public const int GOODS_KING_SUMMON_TICKET = 24;
    public const int GOODS_KNIGHT_SUMMON_TICKET = 25;
    public const int GOODS_QUEEN_SUMMON_TICKET = 26;
    public const int GOODS_ANCIENT_SUMMON_TICKET = 27;
    public const int GOODS_ANCIENT_RUNE_TICKET = 28;
    public const int GOODS_FRIENDLY_MATCH_TICKET = 29;
    public const int GOODS_FOURSTAR_SUMMON_TICKET = 30;
    public const int GOODS_EQUIP_CHALLENGE_TICKET = 31;
    public const int GOODS_SEAL_OF_MOONLIGHT = 32;
    public const int GOODS_SEAL_OF_FLAME = 33;
    public const int GOODS_SEAL_OF_AQUA = 34;
    public const int GOODS_SEAL_OF_PLANT = 35;
    public const int GOODS_SEAL_OF_SUN = 36;
    public const int GOODS_GUILD_WAR_STONE_TICKET = 37;
    public const int GOODS_GUILD_WAR_GOD_TICKET = 38;
    public const int GOODS_GUILD_WAR_COIN = 39;
    public const int GOODS_MORIA_PIECE = 40;
    public const int GOODS_ARENA_TICKET = 41;
    public const int GOODS_SUMMON_RAID_TICKET = 42;
    public const int GOODS_FIVESTAR_SELECT_SUMMON_TICKET = 43;
    public const int GOODS_SOUL_STONE = 45;
    public const int GOODS_DIMENSION_ENERGY = 50;
    public const int GOODS_MOON_PIECE = 51;
    public const int GOODS_FOURSTAR_SELECT_SUMMON_TICKET = 52;
    public const int GOODS_LEGEND_SELECT_SUMMON_TICKET = 53;
    public const int GOODS_EVENT_CASH = 54;
    public const int GOODS_LEGEND_MORIA_PIECE = 55;
    public const int GOODS_KIRKE_PIECE = 56;
    public const int GOODS_DIMENSION_ENERGY_ATTACK = 57;
    public const int GOODS_ARENA_HONOR_REWARD_TICKET = 58;
    public const int GOODS_ARENA_THREE_STAR_REWARD_TICKET = 59;

    public const int MAIL_TYPE_NONE = 0;
    public const int MAIL_TYPE_GMS_CUSTOM_MSG = 10;
    public const int MAIL_TYPE_PRESENT = 21;
    public const int MAIL_TYPE_ATTENDANCE = 30;
    public const int MAIL_TYPE_SHOP = 10003;
    public const int MAIL_TYPE_GMS = 10012;
    public const int MAIL_TYPE_EVENT = 10013;

    public const int SUMMON_NORMAL_BOOK = 1000;
    public const int SUMMON_HIGH_BOOK = 1002;

    public const int MATERIAL_TYPE_FLORA = 1;
    public const int MATERIAL_TYPE_AWAKEN = 2;
    public const int MATERIAL_TYPE_SKILLBOOK = 3;
    public const int MATERIAL_TYPE_FLORA_AWAKENED = 4;
    public const int MATERIAL_TYPE_FOURSTAR_SKILLBOOK = 5;
    public const int MATERIAL_TYPE_LEGEND_AWAKEN = 6;
    public const int MATERIAL_TYPE_LEGEND_SKILLBOOK = 7;

    public static List<int> FREE_SUMMON_IDS = [SUMMON_NORMAL_BOOK, SUMMON_HIGH_BOOK];

    public static List<int> SELECT_SUMMON_IDS = [GOODS_FIVESTAR_SELECT_SUMMON_TICKET, GOODS_FOURSTAR_SELECT_SUMMON_TICKET, GOODS_LEGEND_SELECT_SUMMON_TICKET];

    public static List<int> EQUIPMENT_PURCHASE_COST = [2800, 6720, 13720, 34440, 68880, 137840];
    public static List<float> EQUIPMENT_PURCHASE_MULTI = [1.0f, 1.25f, 1.5f, 2.0f, 3.0f, 4.0f];

    public static List<int> CHARACTER_PURCHASE_TYPE = [GOODS_GOLD, GOODS_GOLD, GOODS_ELYON, GOODS_ELYON, GOODS_ELYON];
    public static List<int> CHARACTER_PURCHASE_COST = [2500, 12000, 80, 750, 2500];

    public const int MAX_MYSTERY_KEY = 3;
    public const int MAX_ENERGY_DIMENSION = 3;
    public const int MAX_ENERGY_DIMENSION_ATTACK = 2;
}
