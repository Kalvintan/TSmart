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
using Lextm.SharpSnmpLib.Security;

namespace TSmart.Views
{
    public partial class LocationsList : ContentPage
    {
        private static readonly HttpClient httpClient = new();
        private readonly string username = "your_username";
        private readonly string password = "your_password";

        private double _swipeThreshold = 100; // Set your threshold distance here
        private double _totalX = 0;

        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);

        public LocationsList(string page, int? zoneID, int? areaID, int? levelID)
        {
            InitializeComponent();

            switch (page)
            {
                case "Zones":
                    Title = "Zones";
                    var zoneViewModel = new LocationsView<LocationZone>(httpClient, username, password);
                    BindingContext = zoneViewModel;
                    _ = zoneViewModel.LoadDataAsync("http://192.168.4.90:5000/api/zones");
                    break;
                case "Areas":
                    Title = "Areas";
                    var areaViewModel = new LocationsView<LocationArea>(httpClient, username, password);
                    BindingContext = areaViewModel;
                    _ = areaViewModel.LoadDataAsync($"http://192.168.4.90:5000/api/areas?Zone_id={zoneID}");
                    break;
                case "Levels":
                    Title = "Levels";
                    var levelViewModel = new LocationsView<LocationLevel>(httpClient, username, password);
                    BindingContext = levelViewModel;
                    _ = levelViewModel.LoadDataAsync($"http://192.168.4.90:5000/api/levels?Zone_id={zoneID}&Area_id={areaID}");
                    break;
                case "Containers":
                    Title = "Containers";
                    var containerViewModel = new LocationsView<LocationContainer>(httpClient, username, password);
                    BindingContext = containerViewModel;
                    _ = containerViewModel.LoadDataAsync($"http://192.168.4.90:5000/api/containers?Zone_id={zoneID}&Area_id={areaID}&Level_id={levelID}");
                    break;
            }
        }

        private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
        {
            switch (e.StatusType)
            {
                case GestureStatus.Started:
                    _totalX = 0;
                    break;
                case GestureStatus.Running:
                    _totalX += e.TotalX;
                    break;
                case GestureStatus.Completed:
                    if (Math.Abs(_totalX) > _swipeThreshold)
                    {
                        // The swipe distance is greater than the threshold
                        // Trigger the action (e.g., show SwipeItems)
                        (sender as SwipeView).IsVisible = true;
                    }
                    break;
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

        private async void OnItemTapped(object sender, EventArgs e)
        {
            if (sender is not View tappedElement) return;

            LocationsList? locationsList = Title switch
            {
                "Zones" when tappedElement.BindingContext is LocationZone selectedZone => new LocationsList("Areas", selectedZone.Zone_id, null, null),
                "Areas" when tappedElement.BindingContext is LocationArea selectedArea => new LocationsList("Levels", selectedArea.Zone_id, selectedArea.Area_id, null),
                "Levels" when tappedElement.BindingContext is LocationLevel selectedLevel => new LocationsList("Containers", selectedLevel.Zone_id, selectedLevel.Area_id, selectedLevel.Level_id),
                _ => null
            };
            Page? page = locationsList;

            if (page != null) await Navigation.PushAsync(page);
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


        private void SetBasicAuth(HttpClient httpClient, string username, string password)
        {
            var authToken = Encoding.ASCII.GetBytes($"{username}:{password}");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
        }

        private async Task ExecuteWithSemaphore(Func<Task> action)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                await action();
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

        private async Task<List<T>> FetchDataAsync<T>(string url)
        {
            SetBasicAuth(httpClient, username, password);
            try
            {
                var response = await httpClient.GetStringAsync(url);
                var apiResponse = JsonConvert.DeserializeObject<List<T>>(response);

                return apiResponse ?? new List<T>();
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"HTTP Request Error: {ex.Message}");
                return new List<T>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Error: {ex.Message}");
                return new List<T>();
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
                        myListView.ItemsSource = await FetchDataAsync<LocationZone>("http://192.168.4.90:5000/api/zones");
                        break;
                    case "Areas":
                        Title = "Areas";
                        myListView.ItemsSource = await FetchDataAsync<LocationArea>($"http://192.168.4.90:5000/api/areas?Zone_id={zoneID}");
                        break;
                    case "Levels":
                        Title = "Levels";
                        myListView.ItemsSource = await FetchDataAsync<LocationLevel>($"http://192.168.4.90:5000/api/levels?Zone_id={zoneID}&Area_id={areaID}");
                        break;
                    case "Containers":
                        Title = "Containers";
                        myListView.ItemsSource = await FetchDataAsync<LocationContainer>($"http://192.168.4.90:5000/api/containers?Zone_id={zoneID}&Area_id={areaID}&Level_id={levelID}");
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