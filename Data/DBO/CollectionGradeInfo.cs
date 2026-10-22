using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CollectionGradeInfo
{
    public long UserID { get; set; }
    public int GroupID { get; set; }
    public int RangeID { get; set; }
    public int Grade { get; set; }
}
