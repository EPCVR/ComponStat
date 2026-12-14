# ComponStat
ComponStat is a C# Libary for viewing component status and information,\
for an example: **Usage, Temperature, VRam, Ram, Storage, Usage,** and **Clock Speeds.**

## How to use:
Make sure to type **`Check.Initialize();`**\
Also  all of the info is in **`ComponStat.VAR`**

## Compatible with:
  Nvidia GPUs\
  AMD GPUs (Partially)\
  _Some_ SSDs\
  Intel CPUs\
  AMD CPUs\
  _Some_ RAM

# Examples:

### Display CPU Name:

```
using ComponStat;

Check.Initialize();
Console.WriteLine("CPU Name: " + VAR.cpuName);
```
