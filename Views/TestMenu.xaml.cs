using MQTTnet.Client;
using MQTTnet;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;
using TSmart.Models;
using System.ComponentModel;
using Zebra.Sdk.Comm;
using Zebra.Sdk.Printer;
using TSmart.Controllers;
using System.Drawing.Printing;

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
                                var printParameters = new PrintLabels.PrintLabelParameters
                                {
                                    Weight = weightMeasurement.Weight.ToString(),
                                    NumberOfCopies = 1,
                                    PrintSpeed = 10,
                                    PrintDarkness = 12,
                                    Name = "SALMON FLTS",
                                    Price = "£1.99",
                                    Location = "WES",
                                    Barcode = "1000000001",
                                    ExpiredDate = 10102024,
                                    PurchaseDate = 10102021,
                                    PackingDate = 10102021
                                };

                                PrintLabels.Print50_80x31_75Label(printParameters);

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
    }
}
