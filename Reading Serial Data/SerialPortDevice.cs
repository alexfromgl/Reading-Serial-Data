using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;

namespace Reading_Serial_Data
{
    public class SerialPortDevice
    {
        public string DeviceID { get; private set; }
        public string Name { get; private set; }
        public string COMPort { get; private set; }
        public SerialPortDevice(ManagementBaseObject device)
        {
            DeviceID = device["DeviceID"].ToString();
            Name = device["Name"].ToString();

            int indexOfCom = Name.IndexOf("(COM");
            COMPort = Name.Substring(indexOfCom + 1, Name.Length - indexOfCom - 2);
        }
    }

    public enum HardwareAction
    { Added, Removed }

    public class COMPorts
    {
        public event EventHandler<HardwareAction> Action;
        public List<SerialPortDevice> SerialPortDevices { get; private set; }

        public COMPorts() { }

        public void Populate()
        {
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE PNPClass = 'Ports'");
            SerialPortDevice[] serialPorts = searcher.Get().Cast<ManagementBaseObject>().ToList().Select(device => new SerialPortDevice(device)).ToArray();
            SerialPortDevices = new List<SerialPortDevice>();
            SerialPortDevices.AddRange(serialPorts);
        }

        public void StartWatcher()
        {
            string query = "SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 2 or EventType = 3";
            ManagementEventWatcher watcher = new ManagementEventWatcher(query);
            watcher.EventArrived += Watcher_EventArrived;
            watcher.Start();
        }

        private static DateTime lastEventTime = DateTime.MinValue;
        private static readonly TimeSpan eventCooldown = TimeSpan.FromSeconds(1);
        private void Watcher_EventArrived(object sender, EventArrivedEventArgs e)
        {
            if (DateTime.Now - lastEventTime < eventCooldown)
            {
                Console.WriteLine("Skip");
                return;
            }
            lastEventTime = DateTime.Now;

            int eventType = Convert.ToInt32(e.NewEvent.Properties["EventType"].Value);

            switch(eventType)
            {
                case 2:
                    Action?.Invoke(this, HardwareAction.Added);
                    Console.WriteLine("Added device");
                    break;
                case 3:
                    Action?.Invoke(this, HardwareAction.Removed);
                    Console.WriteLine("Removed device");
                    break;
            }
        }
    }
}
