using TSmart.Models;
using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using Zebra.Sdk.Comm;
using Zebra.Sdk.Printer;

namespace TSmart.Views
{
    public partial class LocationsList : ContentPage
    {
        private static readonly HttpClient httpClient = new();
        private readonly string username = "your_username";
        private readonly string password = "your_password";

        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);

        public LocationsList(string page, int? zoneID, int? areaID, int? levelID)
        {
            InitializeComponent();

            try
            {
                switch (page)
                {
                    case "Zones":
                        LoadData(page, null, null, null).ConfigureAwait(false);
                        break;
                    case "Areas":
                        LoadData(page, zoneID, null, null).ConfigureAwait(false);
                        break;
                    case "Levels":
                        LoadData(page, zoneID, areaID, null).ConfigureAwait(false);
                        break;
                    case "Containers":
                        LoadData(page, zoneID, areaID, levelID).ConfigureAwait(false);
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading data: {ex.Message}");
            }
        }

        private void OnSwipeStarted(object sender, SwipeStartedEventArgs e)
        {
            Vibration.Vibrate(TimeSpan.FromMilliseconds(50));
            if (e.SwipeDirection == SwipeDirection.Left || e.SwipeDirection == SwipeDirection.Right)
            {
                swipeRefreshLayout.IsEnabled = false;
            }
        }

        private void OnSwipeEnded(object sender, SwipeEndedEventArgs e)
        {
            if (e.SwipeDirection == SwipeDirection.Left || e.SwipeDirection == SwipeDirection.Right)
            {
                swipeRefreshLayout.IsEnabled = true;
            }
        }

        private static void SetBasicAuth(string user, string pass)
        {
            var authToken = Encoding.ASCII.GetBytes($"{user}:{pass}");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
        }

        private async void OnItemTapped(object sender, EventArgs e)
        {
            Page? page = null;

            if (sender is View tappedElement)
            {
                switch (Title)
                {
                    case "Zones":
                        if (tappedElement.BindingContext is LocationZone selectedZone)
                        {
                            Debug.WriteLine($"Selected Zone ID: {selectedZone.Zone_code}");
                            page = new LocationsList("Areas", selectedZone.Zone_id, null, null);
                        }
                        break;
                    case "Areas":
                        if (tappedElement.BindingContext is LocationArea selectedArea)
                        {
                            Debug.WriteLine($"Selected Area ID: {selectedArea.Area_code}");
                            page = new LocationsList("Levels", selectedArea.Zone_id, selectedArea.Area_id, null);
                        }
                        break;
                    case "Levels":
                        if (tappedElement.BindingContext is LocationLevel selectedLevel)
                        {
                            Debug.WriteLine($"Selected Level ID: {selectedLevel.Level_code}");
                            page = new LocationsList("Containers", selectedLevel.Zone_id, selectedLevel.Area_id, selectedLevel.Level_id);
                        }
                        break;
                }

                if (page != null)
                    await Navigation.PushAsync(page);
            }
        }

        private async void OnEditButtonTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                await Navigation.PushAsync(new SettingsList());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                _semaphoreSlim.Release();
            }
        }

        private async void OnDeleteButtonTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                await Navigation.PushAsync(new SettingsList());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                _semaphoreSlim.Release();
            }
        }

        private async void OnReprintButtonTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                View tappedElement = sender as View;
                await Print25x25Label(tappedElement);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                _semaphoreSlim.Release();
            }
        }

        private async Task<List<LocationZone>> FetchZonesDataAsync()
        {
            SetBasicAuth(username, password);

            try
            {
                var response = await httpClient.GetStringAsync("http://192.168.4.90:5000/api/zones");
                var apiResponse = JsonConvert.DeserializeObject<List<LocationZone>>(response);

                if (apiResponse != null)
                {
                    return apiResponse;
                }
                else
                {
                    return [];
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"HTTP Request Error: {ex.Message}");
                return [];
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Error: {ex.Message}");
                return [];
            }
        }

        private async Task<List<LocationArea>> FetchAreasDataAsync(int? zoneID)
        {
            SetBasicAuth(username, password);

            try
            {
                var response = await httpClient.GetStringAsync($"http://192.168.4.90:5000/api/areas?Zone_id={zoneID}");
                var apiResponse = JsonConvert.DeserializeObject<List<LocationArea>>(response);

                if (apiResponse != null)
                {
                    return apiResponse;
                }
                else
                {
                    return [];
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"HTTP Request Error: {ex.Message}");
                return [];
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Error: {ex.Message}");
                return [];
            }
        }

        private async Task<List<LocationLevel>> FetchLevelsDataAsync(int? zoneID, int? areaID)
        {
            SetBasicAuth(username, password);

            try
            {
                var response = await httpClient.GetStringAsync($"http://192.168.4.90:5000/api/levels?Zone_id={zoneID}&Area_id={areaID}");
                var apiResponse = JsonConvert.DeserializeObject<List<LocationLevel>>(response);

                if (apiResponse != null)
                {
                    return apiResponse;
                }
                else
                {
                    return [];
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"HTTP Request Error: {ex.Message}");
                return [];
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Error: {ex.Message}");
                return [];
            }
        }

        private async Task<List<LocationContainer>> FetchContainersDataAsync(int? zoneID, int? areaID, int? levelID)
        {
            SetBasicAuth(username, password);

            try
            {
                var response = await httpClient.GetStringAsync($"http://192.168.4.90:5000/api/containers?Zone_id={zoneID}&Area_id={areaID}&Level_id={levelID}");
                var apiResponse = JsonConvert.DeserializeObject<List<LocationContainer>>(response);

                if (apiResponse != null)
                {
                    return apiResponse;
                }
                else
                {
                    return [];
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"HTTP Request Error: {ex.Message}");
                return [];
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Error: {ex.Message}");
                return [];
            }
        }

        private async Task LoadData(string page, int? zoneID, int? areaID, int? levelID)
        {
            try
            {
                switch (page)
                {
                    case "Zones":
                        Title = "Zones";
                        myListView.ItemsSource = await FetchZonesDataAsync();
                        break;
                    case "Areas":
                        Title = "Areas";
                        myListView.ItemsSource = await FetchAreasDataAsync(zoneID);
                        break;
                    case "Levels":
                        Title = "Levels";
                        myListView.ItemsSource = await FetchLevelsDataAsync(zoneID, areaID);
                        break;
                    case "Containers":
                        Title = "Containers";
                        myListView.ItemsSource = await FetchContainersDataAsync(zoneID, areaID, levelID);
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading data: {ex.Message}");
            }
        }

        private Task Print25x25Label(View tappedElement)
        {
            TcpConnection? connection = null;

            string printerIpAddress = "192.168.4.67";
            int printerPort = 9100;

            int numberOfCopies = 1;
            int PrintSpeed = 4;
            int PrintDarkness = 14;
            string? zplCommand = null;
            string labelLastUpdated = "13.05.2024";

            try
            {
                connection = new TcpConnection(printerIpAddress, printerPort);
                connection.Open();

                var labelMarginX = -8; //Positive to the left, negative to the right
                var labelMarginY = -4; //Positive to the top, negative to the bottom

                ZebraPrinter printer = ZebraPrinterFactory.GetInstance(connection);

                if (tappedElement != null)
                {
                    switch (Title)
                    {
                        case "Zones":
                            if (tappedElement.BindingContext is LocationZone selectedZone)
                            {
                                Debug.WriteLine($"Selected Zone ID: {selectedZone.Zone_code}");

                                zplCommand = $$"""
                                    ^XA
                                    ~TA000
                                    ~JSN
                                    ^LT45
                                    ^MNW
                                    ^MTD
                                    ^PON
                                    ^PMN
                                    ^LH0,0
                                    ^JMA
                                    ^PR{{PrintSpeed}},{{PrintDarkness}}
                                    ^JMA
                                    ^PR5,5
                                    ~SD20
                                    ^JUS
                                    ^LRN
                                    ^CI27
                                    ^PA0,1,1,0
                                    ^XZ

                                    ^XA
                                    ^MMT
                                    ^PW380
                                    ^LS-16
                                    ^FT{{23 + labelMarginX}},{{52 + labelMarginY}}^A0R,11,13^FH\^CI28^FDPRINTED^FS^CI27
                                    ^FT{{13 + labelMarginX}},{{52 + labelMarginY}}^A0R,11,13^FH\^CI28^FDUPDATED^FS^CI27
                                    ^FO0,{{180 + labelMarginY}}^GFA,157,230,5,:Z64:eJylziEOwkAQheF/QgK4WlyvgZtr4bo3YwgCyRHYI1SuaPqYZIuoRrzP/ckDD/gXS85WPC6d8Lha9bjZ7NGs+WNj8Wez1V/N5O/k/vkhdUhmJql2XApGqTBIcNK6cdAClgFkAFPdvRpLMuQ4whd7ZVej:F197
                                    ^FT{{185 + labelMarginX}},{{90 + labelMarginY}}^BOI,6,N,0,N,1,
                                    ^FH\^FD{{selectedZone.Zone_uuid}}^FS
                                    ^FT{{228 + labelMarginX}},{{52 + labelMarginY}}^A0I,41,53^FB228,1,10,C^FH\^CI28^FD{{selectedZone.Zone_code}}\5C&^FS^CI27
                                    ^SL0,1
                                    ^FT{{23 + labelMarginX}},{{104 + labelMarginY}}^A0R,11,13
                                    ^FC%,{,#
                                    ^FH\^CI28^FD%d.%m.%Y^FS^CI27
                                    ^FT{{13 + labelMarginX}},{{104 + labelMarginY}}^A0R,11,13^FH\^CI28^FD{{labelLastUpdated}}^FS^CI27
                                    ^PQ1,0,1,Y
                                    ^XZ
                                    """;
                            }
                            break;
                        case "Areas":
                            if (tappedElement.BindingContext is LocationArea selectedArea)
                            {
                                Debug.WriteLine($"Selected Area ID: {selectedArea.Area_code}");
                                zplCommand = $$"""
                                    ^^XA
                                    ^LL1200
                                    ~TA000
                                    ~JSN
                                    ^LT45
                                    ^MNW
                                    ^MTD
                                    ^PON
                                    ^PMN
                                    ^LH0,0
                                    ^JMA
                                    ^PR{{PrintSpeed}},{{PrintDarkness}}
                                    ~SD20
                                    ^JUS
                                    ^LRN
                                    ^CI27
                                    ^PA0,1,1,0
                                    ^XZ
                                    ^XA
                                    ^MMT
                                    ^PW380
                                    ^LS-16
                                    ^FT22,50^A0R,11,13^FH\^CI28^FDPRINTED^FS^CI27
                                    ^FT12,50^A0R,11,13^FH\^CI28^FDUPDATED^FS^CI27
                                    ^FO0,192^GFA,141,155,5,:Z64:eJyNzbENwgAQQ9EfuaCJxAbMwAZZiQ3uqCgZIaOQUTLClSmimEMwAIVfZelDJPyJmqsy8qYlsrTGvbTFo7THs3TEXHK8GvvL0Kw0C2Enkw1n73DyBnLB0I9fY+px+TDCG1iyO8U=:D83C
                                    ^FT180,91^BOI,9,N,1,N,1,
                                    ^FH\^FD{{selectedArea.Area_uuid}}^FS
                                    ^FT216,51^A0I,42,53^FB216,1,11,C^FH\^CI28^FD{{selectedArea.Zone_code}}\5C&^FS^CI27
                                    ^SL0,1
                                    ^FT22,102^A0R,11,13
                                    ^FC%,{,#
                                    ^FH\^CI28^FD%d.%m.%Y^FS^CI27
                                    ^FT12,102^A0R,11,13^FH\^CI28^FD{{labelLastUpdated}}^FS^CI27
                                    ^PQ1,0,1,Y
                                    ^XZ
                                    """;
                            }
                            break;
                        case "Levels":
                            var selectedLevel = tappedElement.BindingContext as LocationLevel;
                            if (selectedLevel != null)
                            {
                                Debug.WriteLine($"Selected Level ID: {selectedLevel.Level_code}");
                                zplCommand = $$"""
                                    ^^XA
                                    ^LL1200
                                    ~TA000
                                    ~JSN
                                    ^LT45
                                    ^MNW
                                    ^MTD
                                    ^PON
                                    ^PMN
                                    ^LH0,0
                                    ^JMA
                                    ^PR{{PrintSpeed}},{{PrintDarkness}}
                                    ~SD20
                                    ^JUS
                                    ^LRN
                                    ^CI27
                                    ^PA0,1,1,0
                                    ^XZ
                                    ^XA
                                    ^MMT
                                    ^PW380
                                    ^LS-16
                                    ^FT22,50^A0R,11,13^FH\^CI28^FDPRINTED^FS^CI27
                                    ^FT12,50^A0R,11,13^FH\^CI28^FDUPDATED^FS^CI27
                                    ^FO0,192^GFA,141,155,5,:Z64:eJyNzbENwgAQQ9EfuaCJxAbMwAZZiQ3uqCgZIaOQUTLClSmimEMwAIVfZelDJPyJmqsy8qYlsrTGvbTFo7THs3TEXHK8GvvL0Kw0C2Enkw1n73DyBnLB0I9fY+px+TDCG1iyO8U=:D83C
                                    ^FT180,91^BOI,9,N,1,N,1,
                                    ^FH\^FD{{selectedLevel.Zone_code}}^FS
                                    ^FT216,51^A0I,42,53^FB216,1,11,C^FH\^CI28^FD{{selectedLevel.Zone_code}}\5C&^FS^CI27
                                    ^SL0,1
                                    ^FT22,102^A0R,11,13
                                    ^FC%,{,#
                                    ^FH\^CI28^FD%d.%m.%Y^FS^CI27
                                    ^FT12,102^A0R,11,13^FH\^CI28^FD{{labelLastUpdated}}^FS^CI27
                                    ^PQ1,0,1,Y
                                    ^XZ
                                    """;
                            }
                            break;
                    }
                    for (int i = 0; i < numberOfCopies; i++)
                    {
                        connection.Write(Encoding.UTF8.GetBytes(zplCommand));
                    }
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

            return Task.CompletedTask;
        }
    }
}