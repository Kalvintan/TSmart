using CommunityToolkit.Mvvm.Messaging;
using TSmart.Controllers;
using TSmart.Models;


namespace TSmart.Views
{
    public partial class LocationsEditor : ContentPage
    {
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);
        private static readonly HttpClient httpClient = new();
        private bool _edit;

        private LocationZone _currentLocationZone;

        public LocationsEditor(string page, bool edit, int? locationID)
        {
            InitializeComponent();

            _edit = edit;

            if (!edit)
            {
                switch (page)
                {
                    case "Zones":
                        var zoneViewModel = new APIs<LocationZone>();
                        _ = zoneViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/newCode", false);
                        BindingContext = zoneViewModel;
                        break;
                    case "Areas":
                        var areaViewModel = new APIs<LocationArea>();
                        _ = areaViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/areas/newCode?Zone_id={locationID}", false);
                        BindingContext = areaViewModel;
                        break;

                    case "Levels":
                        var levelViewModel = new APIs<LocationLevel>();
                        _ = levelViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/levels/newCode?Area_id={locationID}", false);
                        BindingContext = levelViewModel;
                        break;
                    case "Containers":
                        var containerViewModel = new APIs<LocationContainer>();
                        _ = containerViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/containers/newCode?Level_id={locationID}", false);
                        BindingContext = containerViewModel;
                        break;
                }
            }
            else
            {
                switch (page)
                {
                    case "Zones":
                        var zoneViewModel = new APIs<LocationZone>();
                        _ = zoneViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/getOne?Zone_id={locationID}", true);
                        BindingContext = zoneViewModel;
                        break;
                    case "Areas":
                        var areaViewModel = new APIs<LocationArea>();
                        _ = areaViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/areas/getOne?Area_id={locationID}", true);
                        BindingContext = areaViewModel;
                        break;
                    case "Levels":
                        var levelViewModel = new APIs<LocationLevel>();
                        _ = levelViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/levels/getOne?Level_id={locationID}", true);
                        BindingContext = levelViewModel;
                        break;
                    case "Containers":
                        var containerViewModel = new APIs<LocationContainer>();
                        _ = containerViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/containers/getOne?Container_id={locationID}", true);
                        BindingContext = containerViewModel;
                        break;
                }
            }
        }

        private async void OnImageTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                Guid newUuid = UUID7Generator.NewUuid7();

                var frame = (Frame)sender;
                var tappedItem = frame.BindingContext;

                if (tappedItem is LocationZone locationZone)
                {
                    var photo = await MediaPicker.CapturePhotoAsync();

                    if (photo != null)
                    {
                        locationZone.ImagePath = photo.FullPath;
                        locationZone.ImageName = photo.FileName;
                        OnPropertyChanged(nameof(locationZone.ImagePath));
                    }
                }
                else if (tappedItem is LocationArea locationArea)
                {
                    var photo = await MediaPicker.CapturePhotoAsync();

                    if (photo != null)
                    {
                        locationArea.ImagePath = photo.FullPath;
                        locationArea.ImageName = photo.FileName;
                        OnPropertyChanged(nameof(locationArea.ImagePath));
                    }
                }
                else if (tappedItem is LocationLevel locationLevel)
                {
                    var photo = await MediaPicker.CapturePhotoAsync();

                    if (photo != null)
                    {
                        locationLevel.ImagePath = photo.FullPath;
                        locationLevel.ImageName = photo.FileName;
                        OnPropertyChanged(nameof(locationLevel.ImagePath));
                    }
                }
                else if (tappedItem is LocationContainer locationContainer)
                {
                    var photo = await MediaPicker.CapturePhotoAsync();

                    if (photo != null)
                    {
                        locationContainer.ImagePath = photo.FullPath;
                        locationContainer.ImageName = photo.FileName;
                        OnPropertyChanged(nameof(locationContainer.ImagePath));
                    }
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

        private async void OnBtnSaveTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                var printParameters = new PrintLabels.Print25_00x25_00LabelParameters();
                Guid newUuid = UUID7Generator.NewUuid7();
                switch (BindingContext)
                {
                    case APIs<LocationZone> zoneViewModel:
                        {
                            if (zoneViewModel != null)
                            {
                                if (zoneViewModel.Records[0].ImagePath != null)
                                {
                                    zoneViewModel.IsBusy = true;

                                    string response = await zoneViewModel.UploadImageToFlask(zoneViewModel.Records[0].ImagePath);

                                    if (response != "Error")
                                    {
                                        var locationZone = new LocationZone
                                        {
                                            Zone_code = zoneViewModel.Records[0].Zone_code,
                                            Description = zoneViewModel.Records[0].Description,
                                            Movable = zoneViewModel.Records[0].Movable,
                                            UUID = newUuid.ToString("N").ToUpper(),
                                            ImageName = zoneViewModel.Records[0].ImageName
                                        };

                                        bool addResponse = await zoneViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/insert", locationZone);

                                        zoneViewModel.IsBusy = false;

                                        if (addResponse)
                                        {
                                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                                            {
                                                NumberOfCopies = 1,
                                                PrintSpeed = 10,
                                                PrintDarkness = 12,
                                                UUID = locationZone.UUID,
                                                Code = locationZone.Zone_code
                                            };
                                            PrintLabels.Print25_00x25_00Label(printParameters);

                                            WeakReferenceMessenger.Default.Send(new RefreshLocationsList());
                                            await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Insert failed.", "OK");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("Error", "Upload failed.", "OK");
                                        return;
                                    }
                                }
                                else
                                {
                                    await DisplayAlert("Error", "Please select an image.", "OK");
                                    return;
                                }
                            }

                            break;
                        }
                    case APIs<LocationArea> areaViewModel:
                        {
                            if (areaViewModel != null)
                            {
                                if (areaViewModel.Records[0].ImagePath != null)
                                {
                                    areaViewModel.IsBusy = true;

                                    string response = await areaViewModel.UploadImageToFlask(areaViewModel.Records[0].ImagePath);

                                    if (response != "Error")
                                    {
                                        var locationArea = new LocationArea
                                        {
                                            Zone_id = areaViewModel.Records[0].Zone_id,
                                            Area_code = areaViewModel.Records[0].Area_code,
                                            Description = areaViewModel.Records[0].Description,
                                            Movable = areaViewModel.Records[0].Movable,
                                            UUID = newUuid.ToString("N").ToUpper(),
                                            ImageName = areaViewModel.Records[0].ImageName
                                        };

                                        bool addResponse = await areaViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/areas/insert", locationArea);

                                        areaViewModel.IsBusy = false;

                                        if (addResponse)
                                        {
                                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                                            {
                                                NumberOfCopies = 1,
                                                PrintSpeed = 10,
                                                PrintDarkness = 12,
                                                UUID = locationArea.UUID,
                                                Code = locationArea.Zone_code
                                            };
                                            PrintLabels.Print25_00x25_00Label(printParameters);

                                            WeakReferenceMessenger.Default.Send(new RefreshLocationsList());
                                            await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Insert failed.", "OK");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("Error", "Upload failed.", "OK");
                                        return;
                                    }
                                }
                                else
                                {
                                    await DisplayAlert("Error", "Please select an image.", "OK");
                                    return;
                                }
                            }
                            break;
                        }
                    case APIs<LocationLevel> levelViewModel:
                        {
                            if (levelViewModel != null)
                            {
                                if (levelViewModel.Records[0].ImagePath != null)
                                {
                                    levelViewModel.IsBusy = true;

                                    string response = await levelViewModel.UploadImageToFlask(levelViewModel.Records[0].ImagePath);

                                    if (response != "Error")
                                    {
                                        var locationLevel = new LocationLevel
                                        {
                                            Area_id = levelViewModel.Records[0].Area_id,
                                            Level_code = levelViewModel.Records[0].Level_code,
                                            Description = levelViewModel.Records[0].Description,
                                            Movable = levelViewModel.Records[0].Movable,
                                            UUID = newUuid.ToString("N").ToUpper(),
                                            ImageName = levelViewModel.Records[0].ImageName
                                        };

                                        bool addResponse = await levelViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/levels/insert", locationLevel);

                                        levelViewModel.IsBusy = false;

                                        if (addResponse)
                                        {
                                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                                            {
                                                NumberOfCopies = 1,
                                                PrintSpeed = 10,
                                                PrintDarkness = 12,
                                                UUID = locationLevel.UUID,
                                                Code = locationLevel.Zone_code
                                            };
                                            PrintLabels.Print25_00x25_00Label(printParameters);

                                            WeakReferenceMessenger.Default.Send(new RefreshLocationsList());
                                            await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Insert failed.", "OK");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("Error", "Upload failed.", "OK");
                                        return;
                                    }
                                }
                                else
                                {
                                    await DisplayAlert("Error", "Please select an image.", "OK");
                                    return;
                                }
                            }
                            break;
                        }
                    case APIs<LocationContainer> containerViewModel:
                        {
                            if (containerViewModel != null)
                            {
                                if (containerViewModel.Records[0].ImagePath != null)
                                {
                                    containerViewModel.IsBusy = true;

                                    string response = await containerViewModel.UploadImageToFlask(containerViewModel.Records[0].ImagePath);

                                    if (response != "Error")
                                    {
                                        var locationContainer = new LocationContainer
                                        {
                                            Level_id = containerViewModel.Records[0].Level_id,
                                            Container_code = containerViewModel.Records[0].Container_code,
                                            Description = containerViewModel.Records[0].Description,
                                            Movable = containerViewModel.Records[0].Movable,
                                            UUID = newUuid.ToString("N").ToUpper(),
                                            ImageName = containerViewModel.Records[0].ImageName
                                        };

                                        bool addResponse = await containerViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/containers/insert", locationContainer);
                                        if (addResponse)
                                        {
                                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                                            {
                                                NumberOfCopies = 1,
                                                PrintSpeed = 10,
                                                PrintDarkness = 12,
                                                UUID = locationContainer.UUID,
                                                Code = locationContainer.Zone_code
                                            };
                                            PrintLabels.Print25_00x25_00Label(printParameters);

                                            WeakReferenceMessenger.Default.Send(new RefreshLocationsList());
                                            await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Insert failed.", "OK");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("Error", "Upload failed.", "OK");
                                        return;
                                    }
                                }
                                else
                                {
                                    await DisplayAlert("Error", "Please select an image.", "OK");
                                    return;
                                }
                            }
                            break;
                        }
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

        private async void OnBtnUpdateTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                switch (BindingContext)
                {
                    case APIs<LocationZone> zoneViewModel:
                        {
                            if (zoneViewModel != null)
                            {
                                if (zoneViewModel.Records[0].ImagePath != null)
                                {
                                    zoneViewModel.IsBusy = true;

                                    string response = await zoneViewModel.UploadImageToFlask(zoneViewModel.Records[0].ImagePath);

                                    if (response != "Error")
                                    {
                                        var locationZone = new LocationZone
                                        {
                                            Zone_id = zoneViewModel.Records[0].Zone_id,
                                            Description = zoneViewModel.Records[0].Description,
                                            Movable = zoneViewModel.Records[0].Movable,
                                            ImageName = zoneViewModel.Records[0].ImageName
                                        };

                                        bool updateResponse = await zoneViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/update", locationZone);

                                        zoneViewModel.IsBusy = false;

                                        if (updateResponse)
                                        {
                                            WeakReferenceMessenger.Default.Send(new RefreshLocationsList());
                                            await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Update failed.", "OK");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("Error", "Upload failed.", "OK");
                                        return;
                                    }
                                }
                                else
                                {
                                    await DisplayAlert("Error", "Please select an image.", "OK");
                                    return;
                                }
                            }

                            break;
                        }
                    case APIs<LocationArea> areaViewModel:
                        {
                            if (areaViewModel != null)
                            {
                                if (areaViewModel.Records[0].ImagePath != null)
                                {
                                    areaViewModel.IsBusy = true;
                                    string response = await areaViewModel.UploadImageToFlask(areaViewModel.Records[0].ImagePath);

                                    if (response != "Error")
                                    {
                                        var locationArea = new LocationArea
                                        {
                                            Area_id = areaViewModel.Records[0].Area_id,
                                            Description = areaViewModel.Records[0].Description,
                                            Movable = areaViewModel.Records[0].Movable,
                                            ImageName = areaViewModel.Records[0].ImageName
                                        };

                                        bool updateResponse = await areaViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/areas/update", locationArea);

                                        areaViewModel.IsBusy = false;

                                        if (updateResponse)
                                        {
                                            WeakReferenceMessenger.Default.Send(new RefreshLocationsList());
                                            await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Update failed.", "OK");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("Error", "Upload failed.", "OK");
                                        return;
                                    }
                                }
                                else
                                {
                                    await DisplayAlert("Error", "Please select an image.", "OK");
                                    return;
                                }
                            }
                            break;
                        }
                    case APIs<LocationLevel> levelViewModel:
                        {
                            if (levelViewModel != null)
                            {
                                if (levelViewModel.Records[0].ImagePath != null)
                                {
                                    levelViewModel.IsBusy = true;
                                    string response = await levelViewModel.UploadImageToFlask(levelViewModel.Records[0].ImagePath);

                                    if (response != "Error")
                                    {
                                        var locationLevel = new LocationLevel
                                        {
                                            Level_id = levelViewModel.Records[0].Level_id,
                                            Description = levelViewModel.Records[0].Description,
                                            Movable = levelViewModel.Records[0].Movable,
                                            ImageName = levelViewModel.Records[0].ImageName
                                        };

                                        bool updateResponse = await levelViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/levels/update", locationLevel);

                                        levelViewModel.IsBusy = false;

                                        if (updateResponse)
                                        {
                                            WeakReferenceMessenger.Default.Send(new RefreshLocationsList());
                                            await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Update failed.", "OK");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("Error", "Upload failed.", "OK");
                                        return;
                                    }
                                }
                                else
                                {
                                    await DisplayAlert("Error", "Please select an image.", "OK");
                                    return;
                                }
                            }
                            break;
                        }
                    case APIs<LocationContainer> containerViewModel:
                        {
                            if (containerViewModel != null)
                            {
                                if (containerViewModel.Records[0].ImagePath != null)
                                {
                                    containerViewModel.IsBusy = true;
                                    string response = await containerViewModel.UploadImageToFlask(containerViewModel.Records[0].ImagePath);

                                    if (response != "Error")
                                    {
                                        var locationContainer = new LocationContainer
                                        {
                                            Container_id = containerViewModel.Records[0].Container_id,
                                            Description = containerViewModel.Records[0].Description,
                                            Movable = containerViewModel.Records[0].Movable,
                                            ImageName = containerViewModel.Records[0].ImageName
                                        };

                                        bool updateResponse = await containerViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/containers/update", locationContainer);

                                        containerViewModel.IsBusy = false;

                                        if (updateResponse)
                                        {
                                            WeakReferenceMessenger.Default.Send(new RefreshLocationsList());
                                            await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                                        }
                                        else
                                        {
                                            await DisplayAlert("Error", "Update failed.", "OK");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("Error", "Upload failed.", "OK");
                                        return;
                                    }
                                }
                                else
                                {
                                    await DisplayAlert("Error", "Please select an image.", "OK");
                                    return;
                                }
                            }
                            break;
                        }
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