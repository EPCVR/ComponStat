# ComponStat
C# Libary for viewing component status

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
