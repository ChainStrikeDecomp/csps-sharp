using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class CharacterGradeData
{
    public int id;
    public int sellValue;

    public int NaturalGrade { get => (int)Math.Floor((id % 100000) / 10000f); }
    public int CurrentGrade { get => (int)Math.Floor((id % 10000) / 1000f); }
    public int AttackRange { get => id % 1000; }
    public bool IsLegend { get => id >= 100000; }
}
