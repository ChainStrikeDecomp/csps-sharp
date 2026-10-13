using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class ItemData
{
    public int id;
    public ItemType type;
    public int package;
}

public enum ItemType
{
    none = 0,
    lvup_material = 1,
    set_piece = 2,
    core_stone = 3,
    evo_stone = 4,
    direction_stone = 5,
    direction_stone_piece = 6,
    awk_stone = 7,
    nickname_change = 8,
    slot_add = 9,
    randombox_immediately = 10,
    randombox_mail = 11,
    exp_boost = 12,
    event_item = 13,
    legend_stone = 14,
    legend_evo_stone = 15,
    legend_direction_stone = 16,
    legend_direction_stone_piece = 17,
    select_equip_box_mail_1 = 18,
    select_equip_box_mail_2 = 19
}
