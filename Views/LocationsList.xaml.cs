using TSmart.Models;
using System.Diagnostics;
using TSmart.Controllers;

namespace TSmart.Views
{
    public partial class LocationsList : ContentPage
    {
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);
        private int currentID = 0;
        private APIs<LocationZone> zoneViewModel;
        private APIs<LocationArea> areaViewModel;
        private APIs<LocationLevel> levelViewModel;
        private APIs<LocationContainer> containerViewModel;

        public LocationsList(string page, int? locationID)
        {
            InitializeComponent();

            switch (page)
            {
                case "Zones":
                    zoneViewModel = new APIs<LocationZone>();
                    _ = zoneViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/");
                    Title = "Zones";
                    BindingContext = zoneViewModel;
                    break;
                case "Areas":
                    areaViewModel = new APIs<LocationArea>();
                    _ = areaViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/areas/?Zone_id={locationID}");
                    Title = "Areas";
                    currentID = locationID ?? 0;
                    BindingContext = areaViewModel;
                    break;
                case "Levels":     
                    levelViewModel = new APIs<LocationLevel>();
                    _ = levelViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/levels/?Area_id={locationID}");
                    Title = "Levels";
                    currentID = locationID ?? 0;
                    BindingContext = levelViewModel;
                    break;
                case "Containers":
                    containerViewModel = new APIs<LocationContainer>();
                    _ = containerViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/containers/?Level_id={locationID}");
                    Title = "Containers";
                    currentID = locationID ?? 0;
                    BindingContext = containerViewModel;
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
                    page = new LocationsList("Areas", selectedZone.Zone_id);
                }
                else if (e.SelectedItem is LocationArea selectedArea)
                {
                    page = new LocationsList("Levels", selectedArea.Area_id);
                }
                else if (e.SelectedItem is LocationLevel selectedLevel)
                {
                    page = new LocationsList("Containers", selectedLevel.Level_id);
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

        private async void OnAddButtonTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                if (Title == "Zones")
                {
                    var zoneViewModel = new APIs<LocationZone>();
                    _ = zoneViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/lastCode");
                    BindingContext = zoneViewModel;

                    await Navigation.PushAsync(new LocationsEditor("Zone"));

                    //var zone = new LocationZone()
                    //{
                    //    Zone_id = 1
                    //};

                    //var zoneViewModel = new APIs<LocationZone>();
                    //var result = await zoneViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/insert", zone);
                    //if (result)
                    //{
                    //    _ = zoneViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/");
                    //    BindingContext = zoneViewModel;
                    //}
                }
                else if (Title == "Areas")
                {
                    Debug.WriteLine($"Your are in Areas with Zones {currentID} ");
                }
                else if (Title == "Levels")
                {
                    Debug.WriteLine($"Your are in Levels with Areas {currentID} ");
                }
                else if (Title == "Containers")
                {
                    Debug.WriteLine($"Your are in Containers with Areas {currentID} ");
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