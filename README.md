# ComponStat
[![Downloads](https://img.shields.io/github/downloads/EPCVR/ComponStat/total.svg)](https://github.com/EPCVR/ComponStat/releases)
[![Release](https://img.shields.io/github/v/release/EPCVR/ComponStat)](https://github.com/EPCVR/ComponStat/releases)\
ComponStat is a C# Libary for viewing component status and information,\
for an example: **Usage, Temperature, VRam, Ram, Storage, Usage,** and **Clock Speeds.**

## How to use:
**Install LibreHardwareManager** through _NuGet Package Manager_
Make sure to type **`Check.Initialize();`** to start getting component data\
Type **`Check.EndProgram();`** to stop rendering component data

Admin is required for it to access advanced sensors (ex. Temperature)\
Also all of the info is in **`ComponStat.Hardware`**

### Enable Debug:
**Add ComponStat.Debug.dll** as a dependency then use\
`Check.Initialize(true);` to enable debug on Initialization.

## Compatible with:
  Nvidia GPUs\
  AMD GPUs (Partially)\
  _Some_ SSDs\
  Intel CPUs\
  AMD CPUs\
  _Some_ RAM
  
# Directory
Cores are Logical Proccesors.

Check\
╠Initialize\
╚EndProgram\
Hardware\
╠CPU\
║╠CoreAmt\
║╠Name\
║╠Temperature\
║╠Usage\
║╚ClockSpeed\
║ ╠Core1\
║ ╠Core2\
║ ╠Core3\
║ ╠Core4\
║ ╠Core5\
║ ╠Core6\
║ ╠Core7\
║ ╠Core8\
║ ╠Core9\
║ ╠Core10\
║ ╠Core11\
║ ╠Core12\
║ ╠Core13\
║ ╠Core14\
║ ╠Core15\
║ ╚Core16\
║\
╠GPU\
║╠Nvidia\
║║╠Name\
║║╠Temperature\
║║╠Usage\
║║╚VRAM\
║╚AMD\
║ ╠Name\
║ ╚Usage\
╠RAM\
║╠Name\
║╠SpaceUsed\
║╠SpaceFree\
║╠SpaceTotal\
║╚Usage\
║\
╠Storage\
║╠Name\
║╚Usage\
║\
╠components\
╚hardwareTimer

# Examples:

### Display CPU Statistics:

```
using ComponStat;
using static ComponStat.Hardware;

Check.Initialize(true);
Console.WriteLine($"""
CPU Name: {CPU.Name}
CPU Core Amount: {CPU.coreAmt}
CPU Temperature: {CPU.Temperature}
CPU Usage {CPU.Usage}
""");
```

### Close if CPU Usage >= 75%
```
using System.Threading.Tasks;
using ComponStat;
using static ComponStat.Hardware;

Check.Initialize(false)
while (True)
{
  if (CPU.Usage >= 75)
  {
    Environment.Exit(0);
  }
  await Task.Delay(10000);
}
```
