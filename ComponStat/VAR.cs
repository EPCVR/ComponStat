using LibreHardwareMonitor.Hardware;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Windows.Forms;

namespace ComponStat
{
    /// <summary>
    /// All Hardware Info
    /// </summary>
    public class Hardware
    {
        /// <summary>
        /// <list type="bullet">
        /// <item><description>Name (CPU Name/Model)</description></item>
        /// <item><description>Temperature (CPU Temperature)</description></item>
        /// <item><description>Usage (CPU Usage)</description></item>
        /// <item><description>Core Amt (CPU Core Count)</description></item>
        /// </list>
        /// </summary>
        public static class CPU
        {
            /// <summary>
            /// Amount of cores the CPU has (MAX SUPPORTED is 16).
            /// </summary>
            public static int CoreAmt { get; internal set; } = 16;

            /// <summary>
            /// CPU Model/Name.
            /// </summary>
            public static string Name { get; internal set; } = "";

            /// <summary>
            /// CPU Temperature.
            /// </summary>
            public static double Temperature { get; internal set; }
            
            /// <summary>
            /// CPU Usage.
            /// </summary>
            public static double Usage { get; internal set; }
            public static class ClockSpeed
            {
                public static double Core1 { get; internal set; }
                public static double Core2 { get; internal set; }
                public static double Core3 { get; internal set; }
                public static double Core4 { get; internal set; }
                public static double Core5 { get; internal set; }
                public static double Core6 { get; internal set; }
                public static double Core7 { get; internal set; }
                public static double Core8 {  get; internal set; }
                public static double Core9 { get; internal set; }
                public static double Core10 { get; internal set; }
                public static double Core11 { get; internal set; }
                public static double Core12 { get; internal set; }
                public static double Core14 { get; internal set; }
                public static double Core15 { get; internal set; }
                public static double Core13 { get; internal set; }
                public static double Core16 { get; internal set; }
            }
            
        }

        /// <summary>
        /// GPU Information
        /// <list type="bullet">
        /// <item><description>Nvidia (Full Support)</description></item>
        /// <item><description>AMD (Partial Support)</description></item>
        /// </list>
        /// </summary>
        public static class GPU
        {
            /// <summary>
            /// <list type="bullet">
            /// <item><description>Name (GPU Name/Model)</description></item>
            /// <item><description>Temperature (GPU Temperature)</description></item>
            /// <item><description>Usage (GPU Usage)</description></item>
            /// <item><description>Vram (GPU VRam)</description></item>
            /// </list>
            /// </summary>
            public static class Nvidia
            {
                /// <summary>
                /// GPU Name/Model
                /// </summary>
                public static string Name { get; internal set; } = "";
                /// <summary>
                /// GPU Temperature
                /// </summary>
                public static double Temperature { get; internal set; }
                /// <summary>
                /// GPU Usage percent
                /// </summary>
                public static double Usage { get; internal set; }
                /// <summary>
                /// GPU VRam
                /// </summary>
                public static double VRAM { get; internal set; }
            }
            /// <summary>
            /// <list type="bullet">
            /// <item><description>Name (GPU Name/Model)</description></item>
            /// <item><description>Usage (GPU Usage)</description></item>
            /// </list>
            /// </summary>
            public static class AMD
            {
                /// <summary>
                /// Name (GPU Name/Model)
                /// </summary>
                public static string Name { get; internal set; } = "";
                /// <summary>
                /// Usage (GPU Usage Percent)
                /// </summary>
                public static double Usage { get; internal set; }
                // public static double Temperature { get; internal set; }
                // public static double VRAM { get; internal set; }
            }
        }

        /// <summary>
        /// <list type="bullet">
        /// <item><description>Name (RAM Name)</description></item>
        /// <item><description>SpaceUsed (RAM space used)</description></item>
        /// <item><description>SpaceFree (RAM space free)</description></item>
        /// <item><description>SpaceTotal (RAM space Total)</description></item>
        /// <item><description>Usage (RAM Usage)</description></item>
        /// </list>
        /// </summary>
        public static class RAM
        {
            /// <summary>
            /// Ram Name
            /// </summary>
            public static string Name { get; internal set; } = "";
            /// <summary>
            /// RAM Space Used
            /// </summary>
            public static double SpaceUsed { get; internal set; }
            /// <summary>
            /// Ram Space Free
            /// </summary>
            public static double SpaceFree { get; internal set; }
            /// <summary>
            /// Ram Space Total
            /// </summary>
            public static double SpaceTotal { get; internal set; }
           /// <summary>
           /// Ram Usage
           /// </summary>
            public static double Usage { get; internal set; }
        }
        /// <summary>
        /// <list type="bullet">
        /// <item><description>Name (SSD Name)</description></item>
        /// <item><description>SpaceUsed (SSD SpaceUsed)</description></item>
        /// <item><description>Usage (SSD Usage)</description></item>
        /// </list>
        /// </summary>
        public static class Storage
        {
            /// <summary>
            /// SSD Name
            /// </summary>
            public static string Name { get; internal set; } = "";
            // <summary>
            // SSD Space Used
            // </summary>
            //public static double SpaceUsed { get; internal set; }
            /// <summary>
            /// SSD Usage
            /// </summary>
            public static double Usage { get; internal set; }
        }
        internal static System.ComponentModel.IContainer? components;
        internal static System.Windows.Forms.Timer hardwareTimer = new System.Windows.Forms.Timer();
    }
}