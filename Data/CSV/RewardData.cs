using CSPS.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class RewardData
{
    public int id;
    public int type;
    public int output;
    public int value;
    public int weight;

    public RewardData GetQuantity(int quantity)
    {
        return new()
        {
            id = this.id,
            type = this.type,
            output = this.output,
            value = quantity,
            weight = this.weight
        };
    }

    public RewardData WithLuck(float luck)
    {
        // no luck scaling for these reward types.
        if (this.type == ItemConstants.GOODS_CHAR || this.type == ItemConstants.GOODS_EQUIPMENT || this.type == ItemConstants.GOODS_COSTUME) return this;
        return new()
        {
            id = this.id,
            type = this.type,
            output = this.output,
            value = (int)Math.Floor(luck * this.value),
            weight = this.weight
        };
    }
}
