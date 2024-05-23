using TSmart.Models;
using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using Zebra.Sdk.Comm;
using Zebra.Sdk.Printer;
using TSmart.Controllers;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TSmart.Views
{
    public partial class LocationsList : ContentPage
    {
        private LocationsViewModel viewModel;

        private static readonly HttpClient httpClient = new();
        private readonly string username = "your_username";
        private readonly string password = "your_password";

        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);

        public LocationsList(string page, int? zoneID, int? areaID, int? levelID)
        {
            InitializeComponent();

            if (BindingContext is LocationsViewModel viewModel)
            {
                viewModel.LoadDataAsync();
            }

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
                var printParameters = new PrintLabels.Print25_00x25_00LabelParameters();

                if (sender is View tappedElement)
                {
                    if (Title == "Zones")
                    {
                        if (tappedElement.BindingContext is LocationZone selectedZone)
                        {
                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                            {
                                NumberOfCopies = 1,
                                PrintSpeed = 10,
                                PrintDarkness = 12,
                                UUID = selectedZone.Zone_uuid,
                                Code = selectedZone.Zone_code
                            };
                        }
                    }
                    else if (Title == "Areas")
                    {
                        if (tappedElement.BindingContext is LocationArea selectedArea)
                        {
                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                            {
                                NumberOfCopies = 1,
                                PrintSpeed = 10,
                                PrintDarkness = 12,
                                UUID = selectedArea.Area_uuid,
                                Code = selectedArea.Area_code
                            };
                        }
                    }
                    else if (Title == "Levels")
                    {
                        if (tappedElement.BindingContext is LocationLevel selectedLevel)
                        {
                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                            {
                                NumberOfCopies = 1,
                                PrintSpeed = 10,
                                PrintDarkness = 12,
                                UUID = selectedLevel.Level_uuid,
                                Code = selectedLevel.Level_code
                            };
                        }
                    }
                    else if (Title == "Containers")
                    {
                        if (tappedElement.BindingContext is LocationContainer selectedContainer)
                        {
                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                            {
                                NumberOfCopies = 1,
                                PrintSpeed = 10,
                                PrintDarkness = 12,
                                UUID = selectedContainer.Container_uuid,
                                Code = selectedContainer.Container_code
                            };
                        }
                    }
                    PrintLabels.Print25_00x25_00Label(printParameters);
                }                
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
    }
}