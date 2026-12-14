# ComponStat
ComponStat is a C# Libary for viewing component status and information,\
for an example: **Usage, Temperature, VRam, Ram, Storage, Usage,** and **Clock Speeds.**

## How to use:
**Install LibreHardwareManager** through _NuGet Package Manager_
Make sure to type **`Check.Initialize();`**\
Admin is required for it to access advanced sensors (ex. Temperature)
Also all of the info is in **`ComponStat.Hardware`**

## Compatible with:
  Nvidia GPUs\
  AMD GPUs (Partially)\
  _Some_ SSDs\
  Intel CPUs\
  AMD CPUs\
  _Some_ RAM

# Examples:

### Display CPU Statistics:

```
using static ComponStat.Hardware;

Check.Initialize();
Console.WriteLine($"""
CPU Name: {CPU.Name}
CPU Core Amount: {CPU.coreAmt}
CPU Temperature: {CPU.Temperature}
CPU Usage {CPU.Usage}
""");
```
