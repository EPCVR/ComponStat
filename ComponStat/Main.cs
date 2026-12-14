#region Assembly ComponStat, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// C:\Users\jnune\source\repos\ComponStat\bin\Debug\net11.0\ComponStat.dll
// Decompiled with ICSharpCode.Decompiler 9.1.0.7988
#endregion

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using LibreHardwareMonitor.Hardware;

namespace ComponStat
{
    internal class MainVar
    {
        internal static Computer computer = new Computer();

        internal static string _cachedRamName = string.Empty;

        internal static double _totalPhysicalGb = 0.0;
    }

    internal class Check
    {
        public static void Initialize()
        {
            MainVar.computer.IsCpuEnabled = true;
            MainVar.computer.IsGpuEnabled = true;
            MainVar.computer.IsMemoryEnabled = true;
            MainVar.computer.IsStorageEnabled = true;
            MainVar.computer.IsMotherboardEnabled = true;
            MainVar.computer.IsControllerEnabled = true;
            MainVar.computer.IsNetworkEnabled = true;
            MainVar.computer.Open();
            HardwareInfo.LoadRamHardwareInfo();
            VAR.hardwareTimer.Interval = 1000;
            VAR.hardwareTimer.Tick += HardwareInfo.HardwareTimer_Tick;
            VAR.hardwareTimer.Start();
            HardwareInfo.UpdateHardware();
        }
    }
    internal class HardwareInfo
    {
        internal static void HardwareTimer_Tick(object? sender, EventArgs e)
        {
            UpdateHardware();
        }
        #region RAM
        internal static void LoadRamHardwareInfo()
        {
            try
            {
                var sticks = new List<(string Name, double CapacityGb)>();

                using var searcher = new ManagementObjectSearcher(
                    "SELECT Manufacturer, PartNumber, Capacity FROM Win32_PhysicalMemory");

                using var results = searcher.Get();

                foreach (ManagementObject obj in results)
                {
                    string manufacturer =
                        obj["Manufacturer"]?.ToString()?.Trim() ?? "";

                    string partNumber =
                        obj["PartNumber"]?.ToString()?.Trim() ?? "";

                    double capacity =
                        Convert.ToDouble(obj["Capacity"]) / 1073741824.0;

                    string fullName =
                        $"{manufacturer} {partNumber}".Trim();

                    sticks.Add((
                        string.IsNullOrEmpty(fullName)
                            ? "Unknown RAM"
                            : fullName,
                        capacity
                    ));

                    obj.Dispose();
                }

                MainVar._totalPhysicalGb = sticks.Sum(s => s.CapacityGb);

                string summary = string.Join(" + ", sticks
                    .GroupBy(s => new { s.Name, s.CapacityGb })
                    .Select(g =>
                        $"{g.Count()}x {g.Key.CapacityGb:F0}GB {g.Key.Name}"));

                MainVar._cachedRamName = sticks.Count > 0
                    ? $"{summary} ({sticks.Count} sticks)"
                    : "System Memory";

                VAR.ramName = MainVar._cachedRamName;
            }
            catch (Exception ex)
            {
                VAR.ramName = "System Memory";

                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }
        private void UpdateRam()
        {
            try
            {
                using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem");
                using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
                foreach (ManagementObject item in managementObjectCollection)
                {
                    double num = Convert.ToDouble(item["TotalVisibleMemorySize"]);
                    double num2 = Convert.ToDouble(item["FreePhysicalMemory"]);
                    if (num <= 0.0)
                    {
                        item.Dispose();
                        continue;
                    }

                    double num3 = num - num2;
                    double num4 = num / 1048576.0;
                    double value = num3 / 1048576.0;
                    double value2 = num2 / 1048576.0;
                    double value3 = Math.Clamp(num3 / num * 100.0, 0.0, 100.0);
                    double num5 = ((MainVar._totalPhysicalGb > 0.0) ? MainVar._totalPhysicalGb : num4);
                    VAR.ramUsed = Math.Round(value, 1);
                    VAR.ramTotal = Math.Round(num4, 1);
                    VAR.ramFree = Math.Round(value2, 1);
                    VAR.ramUsage = Math.Round(value3, 1);
                    item.Dispose();
                }
            }
            catch (Exception ex)
            {
                VAR.ramUsed = 0.0;
                VAR.ramFree = 0.0;
                VAR.ramUsage = 0.0;
                Debug.WriteLine(ex.Message);
            }

            UpdateRam();
        }
        #endregion RAM
        internal static void UpdateHardware()
        {
            foreach (IHardware item in MainVar.computer.Hardware)
            {
                item.Update();
                #region NVidia GPU
                if (item.HardwareType == HardwareType.GpuNvidia)
                {
                    VAR.gpuNameNvidia = item.Name;
                    ISensor[] sensors = item.Sensors;
                    foreach (ISensor sensor in sensors)
                    {
                        if (sensor.Value.HasValue)
                        {
                            float value = sensor.Value.Value;
                            if (sensor.SensorType == SensorType.Load && sensor.Name == "GPU Core")
                            {
                                VAR.gpuUsageNvidia = Math.Round(value, 2);
                            }

                            if (sensor.SensorType == SensorType.Temperature && sensor.Name == "GPU Core")
                            {
                                VAR.gpuTempNvidia = Math.Round(value, 1);
                            }

                            if (sensor.SensorType == SensorType.Throughput && sensor.Name == "GPU Memory Used")
                            {
                                float num = value / 1024f;
                                VAR.gpuVramNvidia = Math.Round(num, 1);
                            }
                        }
                    }
                }
                #endregion NVidia GPU
                #region AMD GPU
                else if (item.HardwareType == HardwareType.GpuAmd)
                {
                    VAR.gpuNameAMD = item.Name;
                    ISensor[] sensors2 = item.Sensors;
                    foreach (ISensor sensor2 in sensors2)
                    {
                        if (sensor2.Value.HasValue)
                        {
                            float value2 = sensor2.Value.Value;
                            if (sensor2.SensorType == SensorType.Load && sensor2.Name == "GPU Core")
                            {
                                VAR.gpuUsageAMD = Math.Round(value2, 2);
                            }
                        }
                    }
                }
                #endregion AMD GPU
                #region Intel GPU
                if (item.HardwareType == HardwareType.GpuIntel)
                {

                }
                #endregion Intel GPU
                #region Storage
                if (item.HardwareType == HardwareType.Storage)
                {
                    VAR.storageName = item.Name;
                    ISensor[] sensors3 = item.Sensors;
                    foreach (ISensor sensor3 in sensors3)
                    {
                        if (sensor3.Value.HasValue)
                        {
                            float value3 = sensor3.Value.Value;
                            if (sensor3.SensorType == SensorType.Load && sensor3.Name == "SSD Total")
                            {
                                VAR.storageUsage = Math.Round(value3, 2);
                            }
                        }
                    }
                }
                #endregion Storage
                #region CPU
                if (item.HardwareType != HardwareType.Cpu)
                {
                    VAR.cpuName = item.Name;
                    ISensor[] sensors4 = item.Sensors;
                    foreach (ISensor sensor4 in sensors4)
                    {
                        if (sensor4.Value.HasValue)
                        {
                            float value4 = sensor4.Value.Value;
                            if (sensor4.SensorType == SensorType.Load && sensor4.Name == "CPU Total")
                            {
                                VAR.cpuUsage = Math.Round(value4, 2);
                            }

                            if (sensor4.SensorType == SensorType.Temperature && (sensor4.Name == "CPU Package" || sensor4.Name == "Core (Tctl/Tdie)"))
                            {
                                VAR.cpuTemp = Math.Round(value4, 1);
                            }
                            int coreNum = 1;
                            if (sensor4.SensorType == SensorType.Clock && (sensor4.Name == $"CPU Core #{coreNum}" || sensor4.Name == $"Core #{coreNum}"))
                            {
                                coreNum = coreNum + 1;
                                float num2 = value4;
                                VAR.cpuClock1 = Math.Round(num2, 1);
                            }
                            if (sensor4.SensorType == SensorType.Clock && (sensor4.Name == $"CPU Core #{coreNum}" || sensor4.Name == $"Core #{coreNum}"))
                            {
                                coreNum = coreNum + 1;
                                float num2 = value4;
                                VAR.cpuClock2 = Math.Round(num2, 1);
                            }
                        }
                    }
                }
                #endregion CPU
            }
        }
    }
}