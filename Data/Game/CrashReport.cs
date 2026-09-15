using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CrashReport
{
    public string GID { get; set; }
    public string Nickname { get; set; }
    public string PlayTime { get; set; }
    public string NetworkType { get; set; }
    public string DeviceModelname { get; set; }
    public string DeviceOs { get; set; }
    public string DeviceOsversion { get; set; }
    public string DeviceMemory { get; set; }
    public string GraphicsModelname { get; set; }
    public string GraphicsMemory { get; set; }
    public string Callstack { get; set; }
    public string AppVersion { get; set; }
    public string PatchVersion { get; set; }
    public string ServerUrl { get; set; }
    public string Screenshot { get; set; }
    public string Replay { get; set; }
    public string Env { get; set; }
}
