using TSmart.Models;
using System.Diagnostics;
using TSmart.Controllers;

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

        private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                Page? page = null;
                if (e.SelectedItem is LocationZone selectedZone)
                {
                    page = new LocationsList("Areas", selectedZone.Zone_id, null, null);
                }
                else if (e.SelectedItem is LocationArea selectedArea)
                {
                    page = new LocationsList("Levels", selectedArea.Zone_id, selectedArea.Area_id, null);
                }
                else if (e.SelectedItem is LocationLevel selectedLevel)
                {
                    page = new LocationsList("Containers", selectedLevel.Zone_id, selectedLevel.Area_id, selectedLevel.Level_id);
                }

                ((ListView)sender).SelectedItem = null;

                if (page != null)
                    await Navigation.PushAsync(page);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in OnItemTapped: {ex.Message}");
            }
            finally
            {
                _semaphoreSlim.Release();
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
    }
}