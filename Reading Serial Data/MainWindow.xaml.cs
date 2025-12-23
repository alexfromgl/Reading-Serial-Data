using System;
using System.IO.Ports;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Reading_Serial_Data
{
    public partial class MainWindow : Window
    {
        COMPorts serialPortDevices;
        SerialPort serialPort;
        bool addedDevices = false;

        public MainWindow()
        {
            InitializeComponent();

            serialPort = new SerialPort();

            serialPortDevices = new COMPorts();
            serialPortDevices.Action += (object sender, HardwareAction e) => {
                if (e == HardwareAction.Removed)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        disconnectControls();
                        queryDevices(deviceIdSearch.Text);
                    });
                }
                else
                {
                    addedDevices = true;
                }
            };
            serialPortDevices.StartWatcher();

            foreach (Parity enumValue in Enum.GetValues(typeof(Parity)))
            {
                parityCmb.Items.Add(new ComboBoxItem { Content = enumValue.ToString(), Tag = enumValue });
            }

            foreach (StopBits enumValue in Enum.GetValues(typeof(StopBits)))
            {
                if (enumValue != StopBits.None)
                {
                    stopBitsCmb.Items.Add(new ComboBoxItem { Content = enumValue.ToString(), Tag = enumValue });
                }
            }

            queryDevices(deviceIdSearch.Text);
            searchBtn.Click += (s, e) => { queryDevices(deviceIdSearch.Text); };

            this.Title = App.ApplicationName + " - Disconnected";
        }

        public void SetControlsStatus(bool Connected)
        {
            deviceIdSearch.IsEnabled = !Connected;
            searchBtn.IsEnabled = !Connected;
            commandSend.IsEnabled = Connected;
            connectBtn.Content = Connected ? "Disconnect" : "Connect";
            statuLED.Foreground = Connected ? Brushes.LimeGreen : Brushes.Red;
            serialPortsListCmb.IsEnabled = !Connected;
            parityCmb.IsEnabled = !Connected;
            baudRatesCmb.IsEnabled = !Connected;
            stopBitsCmb.IsEnabled = !Connected;
            if (Connected)
            {
                serialReadTxtBox.Document.Blocks.Clear();
            }
            else
            {
                this.Title = App.ApplicationName + " - Disconnected";
                lblStatus.Text = "Disconnected";
            }
        }

        private void connect_Click(object sender, RoutedEventArgs e)
        {
            string serialSelected;
            int baudRate;
            Parity parity;
            StopBits stopBits;
            try
            {
                if (connectBtn.Content.ToString() == "Connect")
                {
                    serialSelected = serialPortsListCmb.SelectedValue.ToString();
                    parity = (Parity)parityCmb.SelectedValue;
                    baudRate = Convert.ToInt32(baudRatesCmb.SelectedValue.ToString());
                    stopBits = (StopBits)stopBitsCmb.SelectedValue;
                    serialPort = new SerialPort(serialSelected, baudRate, parity);
                    serialPort.StopBits = stopBits;
                    serialPort.DataReceived += new SerialDataReceivedEventHandler(SerialPort1_DataReceived);
                    serialPort.Open();
                    lblStatus.Text = $"Connected on port {serialPortsListCmb.SelectedValue}";
                    this.Title = $"{App.ApplicationName} - {serialPortsListCmb.SelectedValue}";
                    SetControlsStatus(true);
                }
                else
                {
                    disconnectControls();
                    if(addedDevices)
                    {
                        addedDevices = false;
                        queryDevices(deviceIdSearch.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }

        private void SerialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;

            string received = sp.ReadExisting();

            Application.Current.Dispatcher.Invoke(() =>
            {
                serialReadTxtBox.AddReceived(received);
            });
        }

        private void sendCommand()
        {
            serialReadTxtBox.AddSendCommand(commandSend.Text);
            serialPort.Write(commandSend.Text);
            commandSend.Text = "";
            commandSend.Focus();
        }

        private void send_Click(object sender, RoutedEventArgs e)
        {
            sendCommand();
        }

        private void commandSend_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            sendBtn.IsEnabled = textBox.Text.Length > 0;
        }

        private void commandSend_PreviewKeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                sendCommand();
            }
        }

        #region Functions

        private void queryDevices(string deviceIdSearch)
        {
            serialPortDevices.Populate();
            serialPortsListCmb.ItemsSource = serialPortDevices.SerialPortDevices.Where(w1 => w1.DeviceID.Contains(deviceIdSearch)).ToArray();
            if (serialPortsListCmb.Items.Count > 0)
            {
                serialPortsListCmb.SelectedIndex = 0;
                connectBtn.IsEnabled = true;
            }
            else
            {
                connectBtn.IsEnabled = false;
            }
        }

        public void disconnectControls()
        {
            serialPort.DataReceived -= new SerialDataReceivedEventHandler(SerialPort1_DataReceived);
            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }
            serialPort = new SerialPort();
            SetControlsStatus(false);
        }

        #endregion     
    }
}
