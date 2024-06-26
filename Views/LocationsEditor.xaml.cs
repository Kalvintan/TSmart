using TSmart.Models;
using System.Text;
using System.Net.Http.Headers;
using TSmart.Controllers;
using System.Diagnostics;
using static TSmart.Views.LocationsEditor;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;


namespace TSmart.Views
{
    public partial class LocationsEditor : ContentPage
    {
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);
        private static readonly HttpClient httpClient = new();
        string newFilePath;
        string imagePath;

        private LocationZone _currentLocationZone;

        public LocationsEditor(string page, int? locationID)
        {
            InitializeComponent();

            switch (page)
            {
                case "Zones":
                    var zoneViewModel = new APIs<LocationZone>();
                    _ = zoneViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/newCode");
                    BindingContext = zoneViewModel;
                    break;
                case "Areas":
                    var areaViewModel = new APIs<LocationArea>();
                    _ = areaViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/areas/newCode?Zone_id={locationID}");
                    BindingContext = areaViewModel;
                    break;

                case "Levels":
                    var levelViewModel = new APIs<LocationLevel>();
                    _ = levelViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/levels/newCode?Area_id={locationID}");
                    BindingContext = levelViewModel;
                    break;
                case "Containers":
                    var containerViewModel = new APIs<LocationContainer>();
                    _ = containerViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/containers/newCode?Level_id={locationID}");
                    BindingContext = containerViewModel;
                    break;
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

                string uniqueFileName = $"{newUuid.ToString("N").ToUpper()}.jpg";

                if (tappedItem is LocationZone locationZone)
                {
                    var photo = await MediaPicker.CapturePhotoAsync();

                    if (photo != null)
                    {
                        //imagePath = Path.Combine(FileSystem.AppDataDirectory, photo.FileName);
                        //using var stream = await photo.OpenReadAsync();
                        //using var newStream = File.OpenWrite(imagePath);
                        //await stream.CopyToAsync(newStream);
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
                        //imagePath = Path.Combine(FileSystem.AppDataDirectory, uniqueFileName);
                        //using var stream = await photo.OpenReadAsync();
                        //using var newStream = File.OpenWrite(imagePath);
                        //await stream.CopyToAsync(newStream);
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
                        //imagePath = Path.Combine(FileSystem.AppDataDirectory, uniqueFileName);
                        //using var stream = await photo.OpenReadAsync();
                        //using var newStream = File.OpenWrite(imagePath);
                        //await stream.CopyToAsync(newStream);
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
                        //imagePath = Path.Combine(FileSystem.AppDataDirectory, uniqueFileName);
                        //using var stream = await photo.OpenReadAsync();
                        //using var newStream = File.OpenWrite(imagePath);
                        //await stream.CopyToAsync(newStream);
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

        private async void DownloadPicture(object sender, EventArgs e)
        {
            string filename = "1f2d290aac494dd0868a28b5186d1159.jpg";  // Change this to the desired filename
            string url = $"{AppConfig.Host}:{AppConfig.Port01}/images/download/{filename}";


            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);


                if (response.IsSuccessStatusCode)
                {
                    var imageStream = await response.Content.ReadAsStreamAsync();
                    if (imageStream != null)
                    {
                        Stream stream = await response.Content.ReadAsStreamAsync();

                        string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), filename);

                        using (FileStream fileStream = File.Create(filePath))
                        {
                            await stream.CopyToAsync(fileStream);
                        }

                        var frame = (Frame)sender;
                        var tappedItem = frame.BindingContext;
                        if (tappedItem is LocationZone locationZone)
                        {
                            locationZone.ImagePath = filePath;
                            OnPropertyChanged(nameof(locationZone.ImagePath));
                        }
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to download image.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void OnBtnSaveTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                Guid newUuid = UUID7Generator.NewUuid7();
                switch (BindingContext)
                {
                    case APIs<LocationZone> zoneViewModel:
                        {
                            if (zoneViewModel != null)
                            {
                                string response = await zoneViewModel.UploadImageToFlask(zoneViewModel.Records[0].ImagePath);

                                var locationZone = new LocationZone
                                {
                                    Zone_code = zoneViewModel.Records[0].Zone_code,
                                    Description = zoneViewModel.Records[0].Description,
                                    Movable = zoneViewModel.Records[0].Movable,
                                    UUID = newUuid.ToString("N").ToUpper(),
                                    ImageName = zoneViewModel.Records[0].ImageName
                                };

                                await zoneViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/zones/", locationZone);
                            }

                            
                            break;
                        }
                    case APIs<LocationArea> areaViewModel:
                        {
                            if (areaViewModel != null)
                            {
                                string response = await areaViewModel.UploadImageToFlask(areaViewModel.Records[0].ImagePath);

                                var locationArea = new LocationArea
                                {
                                    Zone_id = areaViewModel.Records[0].Zone_id,
                                    Area_code = areaViewModel.Records[0].Area_code,
                                    Description = areaViewModel.Records[0].Description,
                                    Movable = areaViewModel.Records[0].Movable,
                                    UUID = newUuid.ToString("N").ToUpper(),
                                    ImageName = areaViewModel.Records[0].ImageName
                                };

                                await areaViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/areas/", locationArea);
                            }
                            break;
                        }
                    case APIs<LocationLevel> levelViewModel:
                        {
                            if (levelViewModel != null)
                            {
                                string response = await levelViewModel.UploadImageToFlask(levelViewModel.Records[0].ImagePath);

                                var locationLevel = new LocationLevel
                                {
                                    Area_id = levelViewModel.Records[0].Area_id,
                                    Level_code = levelViewModel.Records[0].Level_code,
                                    Description = levelViewModel.Records[0].Description,
                                    Movable = levelViewModel.Records[0].Movable,
                                    UUID = newUuid.ToString("N").ToUpper(),
                                    ImageName = levelViewModel.Records[0].ImageName
                                };

                                await levelViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/levels/", locationLevel);
                            }
                            break;
                        }
                    case APIs<LocationContainer> containerViewModel:
                        {
                            if (containerViewModel != null)
                            {
                                string response = await containerViewModel.UploadImageToFlask(containerViewModel.Records[0].ImagePath);

                                var locationContainer = new LocationContainer
                                {
                                    Level_id = containerViewModel.Records[0].Level_id,
                                    Container_code = containerViewModel.Records[0].Container_code,
                                    Description = containerViewModel.Records[0].Description,
                                    Movable = containerViewModel.Records[0].Movable,
                                    UUID = newUuid.ToString("N").ToUpper(),
                                    ImageName = containerViewModel.Records[0].ImageName
                                };

                                await containerViewModel.PostDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/containers/", locationContainer);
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