using LibreHardwareMonitor.Hardware;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace ComponStat
{
    public class VAR
    {
        public static string cpuName, gpuNameNvidia, gpuNameAMD,ramName, storageName;
        public static double cpuTemp, cpuUsage, cpuClock1, cpuClock2, cpuClock3, cpuClock4, cpuClock5, cpuClock6, cpuClock7, cpuClock8, cpuClock9, cpuClock10, cpuClock11, cpuClock12, cpuClock13, cpuClock14, cpuClock15, cpuClock16;
        public static double gpuTempNvidia, gpuUsageNvidia, gpuVramNvidia;
        public static double gpuUsageAMD/*, gpuTempAMD, gpuVramAMD*/;
        public static double ramUsed, ramFree, ramUsage, ramTotal;
        public static double storageTemp, storageUsed, storageUsage;

        public static System.ComponentModel.IContainer components;
        public static System.Windows.Forms.Timer hardwareTimer = new System.Windows.Forms.Timer();




    }
}