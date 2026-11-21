using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class DBCount
{
    public int Count { get; set; }
}

public class DBGroupCount
{
    public int Count { get; set; }
    public int Group { get; set; }
}

public class DBAverage
{
    public float Average { get; set; }
}

public class DBMax
{
    public long Max { get; set; }
}
