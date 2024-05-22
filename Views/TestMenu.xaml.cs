using MQTTnet.Client;
using MQTTnet;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;
using TSmart.Models;
using System.ComponentModel;
using Zebra.Sdk.Comm;
using Zebra.Sdk.Printer;

namespace TSmart.Views
{
    public partial class TestMenu : ContentPage
    {
        private static IMqttClient? mqttClient;
        private event PropertyChangedEventHandler? PropertyChanged;
        private Button? btnAdditional;
        private Label? myLabel;
        private WeightMeasurement? _measurement;
        private WeightMeasurement Measurement
        {
            get { return _measurement; }
            set
            {
                if (_measurement != value)
                {
                    _measurement = value;
                    OnPropertyChanged(nameof(Measurement));
                }
            }
        }

        public TestMenu()
        {
            InitializeComponent();

            BindingContext = new WeightMeasurement();
        }

        [Obsolete]
        private Task HandleReceivedMessage(MqttApplicationMessageReceivedEventArgs e)
        {
            var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
            Debug.WriteLine($"Received message: {payload}");

            Device.BeginInvokeOnMainThread(() =>
            {
                var weightMeasurement = JsonConvert.DeserializeObject<WeightMeasurement>(payload);

                if (weightMeasurement.Status == "OFFLINE")
                {
                    bdStatusResult.BackgroundColor = Colors.Red;
                }
                else if (weightMeasurement.Status == "ONLINE")
                {
                    bdStatusResult.BackgroundColor = Colors.Green;
                    if (weightMeasurement.Weight_Status == "STABLE")
                    {
                        lbWeightResult.TextColor = Colors.Green;

                        int countdownSeconds = 5;

                        Device.StartTimer(TimeSpan.FromSeconds(1), () =>
                        {
                            countdownSeconds--;

                            // Update the UI with the countdown value
                            lbWeightStatusResult.Text = $"{weightMeasurement.Weight_Status} - {countdownSeconds}";

                            if (countdownSeconds == 0)
                            {
                                PrintLabel(weightMeasurement.Weight.ToString());
                                AddButton();
                                return false;
                            }

                            return true;
                        });
                    }
                    else
                    {
                        dynamicBorder.Content = null;
                        lbWeightResult.TextColor = Colors.Black;
                    }
                }

                BindingContext = weightMeasurement;
            });

            return Task.CompletedTask;
        }
        private void OnAdditionalButtonClicked(object sender, EventArgs e)
        {
            // Handle the button click event here
            // For example, display a message box
            DisplayAlert("Button Clicked", "Additional Button Clicked!", "OK");
        }
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ConnectAsync();
        }
        protected override async void OnDisappearing()
        {
            base.OnDisappearing();
            await DisconnectAsync();
        }

        private async Task ConnectAsync()
        {
            string broker = "192.168.4.4";
            int port = 1883;
            string clientId = Guid.NewGuid().ToString();
            string topic = "weight_measurement";
            string username = "smarthome";
            string password = "482ypgDHBDpBco1Rh8";

            // Create a MQTT client factory
            var factory = new MqttFactory();

            // Create a MQTT client instance
            mqttClient = factory.CreateMqttClient();

            // Create MQTT client options
            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(broker, port) // MQTT broker address and port
                .WithCredentials(username, password) // Set username and password
                .WithClientId(clientId)
                .WithCleanSession()
                .Build();

            // Connect to MQTT broker
            var connectResult = await mqttClient.ConnectAsync(options);

            if (connectResult.ResultCode == MqttClientConnectResultCode.Success)
            {
                Console.WriteLine("Connected to MQTT broker successfully.");

                // Subscribe to a topic
                await mqttClient.SubscribeAsync(topic);

                mqttClient.ApplicationMessageReceivedAsync += e =>
                {
                    if (e.ApplicationMessage.Retain)
                    {
                        HandleReceivedMessage(e);
                    }
                    else
                    {
                        HandleReceivedMessage(e);
                    }

                    return Task.CompletedTask;
                };
            }
            else
            {
                Console.WriteLine($"Failed to connect to MQTT broker: {connectResult.ResultCode}");
            }
        }
        private void AddButton()
        {
            // Create a new Button
            btnAdditional = new Button
            {
                Text = "REPRINT",
                CornerRadius = 0,
                FontSize = 20,
                BackgroundColor = Color.FromHex("#FFFF0000"),
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            // Add a click event handler to the button
            btnAdditional.Clicked += OnAdditionalButtonClicked;

            // Add the button to the layout
            dynamicBorder.Content = btnAdditional;
            Grid.SetRow(btnAdditional, 0);
            Grid.SetColumn(btnAdditional, 1);
        }
        private static async Task DisconnectAsync()
        {
            if (mqttClient != null && mqttClient.IsConnected)
            {
                Console.WriteLine("Disconnected to MQTT broker successfully.");
                await mqttClient.DisconnectAsync();
            }
        }
        private static void PrintLabel(string weight)
        {
            TcpConnection? connection = null;

            string printerIpAddress = "192.168.4.67";
            int printerPort = 9100;

            int numberOfCopies = 1;
            int PrintSpeed = 10;
            int PrintDarkness = 12;

            string name = "SALMON FLTS";
            string price = "£1.99";
            string location = "WES";
            string barcode = "1000000001";
            int expiredDate = 10102024;
            int purchaseDate = 10102021;
            int packingDate = 10102021;

            try
            {
                // Replace "192.168.1.100" with the IP address of your Zebra printer on the Wi-Fi network
                connection = new TcpConnection(printerIpAddress, printerPort);
                connection.Open();

                ZebraPrinter printer = ZebraPrinterFactory.GetInstance(connection);

                // Create a ZPL command to print the text
                string zplCommand = $"""
                    ^^XA
                    ~TA000
                    ~JSN
                    ^LT0
                    ^MNW
                    ^MTD
                    ^PON
                    ^PMN
                    ^LH0,0
                    ^JMA
                    ^PR{PrintSpeed},{PrintDarkness}
                    ~SD20
                    ^JUS
                    ^LRN
                    ^CI27
                    ^PA0,1,1,0
                    ^XZ
                    ^XA
                    ^MMT
                    ^PW384
                    ^LL200
                    ^LS0
                    ^FT370,49^A0I,31,30^FH\^CI28^FDPUR^FS^CI27
                    ^FPH,2^FT370,13^A0I,31,30^FH\^CI28^FDPAC^FS^CI27
                    ^FPH,2^FT370,83^A0I,31,30^FH\^CI28^FDEXP^FS^CI27
                    ^FO17,116^GFA,93,92,4,:Z64:eJxj/sPAwP+fgcH+fwODHXsDgw0Q1/A3gPn2QHF5IGYHshnYIZgRzIfokednYJBDwvUgDBSv/wfEPxgYAEV6FdY=:9A2C
                    ^FT113,11^BOI,4,N,202,N,1,
                    ^FH\^FD{barcode}^FS
                    ^FT302,47^A0I,31,30^FH\^CI28^FD{purchaseDate}^FS^CI27
                    ^FT302,13^A0I,31,30^FH\^CI28^FD{packingDate}^FS^CI27
                    ^FT384,161^A0I,34,33^FB359,1,9,R^FH\^CI28^FD{price}^FS^CI27
                    ^FO266,132^GB102,49,47^FS
                    ^LRY^FT368,142^A0I,39,38^FH\^CI28^FD{name}^FS^CI27^LRN
                    ^FT384,124^A0I,34,33^FB348,1,9,R^FH\^CI28^FD{weight}^FS^CI27
                    ^FT134,11^A0R,31,30^FH\^CI28^FD{location}^FS^CI27
                    ^FT302,83^A0I,31,30^FH\^CI28^FD{expiredDate}^FS^CI27
                    ^PQ1,,,Y
                    ^XZ
                    """;

                // Send the ZPL command to the printer multiple times for the desired number of copies
                for (int i = 0; i < numberOfCopies; i++)
                {
                    connection.Write(Encoding.UTF8.GetBytes(zplCommand));
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                // Close the connection
                connection?.Close();
            }
        }
    }
}
