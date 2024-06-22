using TSmart.Models;
using System.Text;
using System.Net.Http.Headers;
using TSmart.Controllers;
using System.Diagnostics;
using static TSmart.Views.LocationsEditor;
using System.Collections.ObjectModel;


namespace TSmart.Views
{
    public partial class LocationsEditor : ContentPage
    {
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);

        string newFilePath;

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

        private static readonly HttpClient httpClient = new();

        private async void OnImageTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();


            try
            {
                var file = await MediaPicker.CapturePhotoAsync();
                await LoadPhotoAsync(file);

                async Task LoadPhotoAsync(FileResult photo)
                {
                    if (photo != null)
                    {
                        var localFilePath = Path.Combine(FileSystem.AppDataDirectory, photo.FileName);
                        using (var stream = await photo.OpenReadAsync())
                        using (var newStream = File.OpenWrite(localFilePath))
                        {
                            await stream.CopyToAsync(newStream);
                        }

                        IsBusy = true;
                        await UploadImageToFlaskAsync(photo);
                    }

                    //PhotoPath = newFile;
                    //imgTesting.Source = PhotoPath;//Show on the front page
                }
                //await Navigation.PushAsync(new AddZone());
                //await Navigation.PushAsync(new TestMenu());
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
                            locationZone.Image = filePath;
                            OnPropertyChanged(nameof(locationZone.Image));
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

        private readonly string username = "your_username";
        private readonly string password = "your_password";

        private static void SetBasicAuth(string user, string pass)
        {
            var authToken = Encoding.ASCII.GetBytes($"{user}:{pass}");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
        }

        public async Task UploadImageToFlaskAsync(FileResult photo)
        {
            if (photo == null)
                return;

            newFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
            using (var stream = await photo.OpenReadAsync())
            using (var newStream = File.OpenWrite(newFilePath))
                await stream.CopyToAsync(newStream);

            IsBusy = false;
        }

        public async Task<string> UploadFileAsync(string filePath)
        {
            SetBasicAuth(username, password);

            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(File.OpenRead(filePath));
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
            content.Add(fileContent, "file", Path.GetFileName(filePath));

            var response = await httpClient.PostAsync($"{AppConfig.Host}:{AppConfig.Port01}/images/upload", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return responseContent;
        }

        private async void OnReprintButtonTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                var result = await UploadFileAsync(newFilePath);
                Console.WriteLine(result);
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