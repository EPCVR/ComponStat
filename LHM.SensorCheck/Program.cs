using LibreHardwareMonitor.Hardware;
using System.Text;
using System.Windows.Forms;

namespace LibreHardwareMonitor.Check
{
    internal class Program
    {
        [STAThread]
        static void Main()
        {
            var computer = new Computer
            {
                IsCpuEnabled = true,
                IsGpuEnabled = true,
                IsMemoryEnabled = true,
                IsMotherboardEnabled = true,
                IsStorageEnabled = true,
                IsNetworkEnabled = true,
                IsControllerEnabled = true
            };

            computer.Open();

            // Create output BEFORE the loop
            StringBuilder output = new StringBuilder();

            foreach (IHardware hardware in computer.Hardware)
            {
                hardware.Update();

                output.AppendLine($"[{hardware.HardwareType}] {hardware.Name} ({hardware.Identifier})");

                foreach (ISensor sensor in hardware.Sensors)
                {
                    output.AppendLine($"   - [{sensor.SensorType}] {sensor.Name} | ID: {sensor.Identifier} | Val: {sensor.Value}");
                }

                foreach (IHardware sub in hardware.SubHardware)
                {
                    sub.Update();

                    output.AppendLine($"   > SubHardware: {sub.Name}");

                    foreach (ISensor sensor in sub.Sensors)
                    {
                        output.AppendLine($"      - [{sensor.SensorType}] {sensor.Name} | ID: {sensor.Identifier} | Val: {sensor.Value}");
                    }
                }

                output.AppendLine();
            }

            Console.WriteLine(output.ToString());
            Clipboard.SetText(output.ToString());

            Console.WriteLine("copied");

            computer.Close();
        }
    }
}