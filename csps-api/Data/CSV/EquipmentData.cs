using CSPS.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class EquipmentData
{
    public int id;
    public int type;
    public int grade;
    public int slot;
    public int set;
    public int mainStat;
    public int mainValue;
    public int prefixRate;
    public int optionRateId;
    public int optionId;
    public int enchantId;
    public int awakenId;
    public int disassemble;
    public int skillId;

    public List<OptionRateData> Rates
    {
        get => [.. CSVManager.EquipmentOptionRates.Where(x => x.id == optionRateId)];
    }

    public List<OptionData> PropertyOptions
    {
        get => [.. CSVManager.EquipmentOptions.Where(x => x.id == optionId)];
    }

    public List<OptionData> EnchantOptions
    {
        get => [.. CSVManager.EquipmentOptions.Where(x => x.id == enchantId)];
    }

    public List<OptionData> AwakenOptions
    {
        get => [.. CSVManager.EquipmentOptions.Where(x => x.id == awakenId)];
    }

    public class OptionRateData
    {
        public int id;
        public int count;
        public int weight;
        public int sellValue;
    }

    public class OptionData
    {
        public int id;
        public int target;
        public int min;
        public int max;
    }
}
