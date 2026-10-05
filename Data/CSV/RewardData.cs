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
}
