using CommunityToolkit.Mvvm.Messaging;
using TSmart.Models;
using System.Text;
using System.Net.Http.Headers;
using TSmart.Controllers;
using static System.Net.Mime.MediaTypeNames;

namespace TSmart.Views
{
    public partial class DashboardPage : ContentPage
    {
        public string PhotoPath { get; set; } = null;
        private bool _isButtonClicked = false;
        private SemaphoreSlim _semaphoreSlim = new(1, 1);

        public DashboardPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Register the messenger when the DashboardPage appears
            WeakReferenceMessenger.Default.Register<OpenInventoryMenuMessage>(this, OnOpenInventoryMenuMessageReceived);
            WeakReferenceMessenger.Default.Register<UnregisterMessage>(this, (recipient, message) =>
            {
                WeakReferenceMessenger.Default.Unregister<OpenInventoryMenuMessage>(this);
            });
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // Optionally, unregister the messenger when the DashboardPage disappears
            WeakReferenceMessenger.Default.Unregister<OpenInventoryMenuMessage>(this);
            WeakReferenceMessenger.Default.Unregister<UnregisterMessage>(this);
        }

        private void OnOpenInventoryMenuMessageReceived(object recipient, OpenInventoryMenuMessage message)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new ProductDetailsExtract(message.Result));
            });
        }

        private async void OnScanXTapped(object sender, EventArgs e)
        {
            //ProductDetails test = new()
            //{
            //    Company = "Test Company",
            //    Product_Name = "Test Product",
            //    PurchaseDate = DateTime.Now,
            //    ExpiredDate = DateTime.Now.AddMonths(6),
            //    ProductWeightVolumeDetails = new ProductWeightVolumeDetails
            //    {
            //        Details = "Test Details",
            //        ItemsPerPack = 1,
            //        IndividualWeightVolumeNumber = 1,
            //        IndividualWeightVolumeUnit = "kg",
            //        TotalWeightVolumeNumber = "1",
            //        TotalWeightVolumeUnit = "kg"
            //    },
            //    Image = "test.png"
            //};

            //await Navigation.PushAsync(new ProductDetailsInput(test));

            //var viewModel = new APIs<ProductDetails>();
        }

        private async void OnEmptyTapped(object sender, EventArgs e)
        {
            string filename = "1f2d290aac494dd0868a28b5186d1159.jpg";  // Change this to the desired filename
            string url = $"http://192.168.4.90:5000/api/download/{filename}";

            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var imageStream = await response.Content.ReadAsStreamAsync();
                    if (imageStream != null)
                    {
                        Stream stream = await response.Content.ReadAsStreamAsync();

                        string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "1f2d290aac494dd0868a28b5186d1159.jpg");

                        using (FileStream fileStream = File.Create(filePath))
                        {
                            await stream.CopyToAsync(fileStream);
                        }

                        //var memoryStream = new MemoryStream();
                        //await imageStream.CopyToAsync(memoryStream);
                        //memoryStream.Position = 0;

                        imgTesting.Source = ImageSource.FromFile(filePath);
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

        private async void OnSettingTapped(object sender, EventArgs e)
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

        private static void OnTestTapped(object sender, EventArgs e)
        {
            var printParameters = new PrintLabels.PrintLabelParameters
            {
                Weight = "5kg",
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

            //if (_semaphoreSlim.CurrentCount == 0) return;
            //await _semaphoreSlim.WaitAsync();

            //try
            //{
            //    var status = await Permissions.RequestAsync<Permissions.Camera>();
            //    if (status != PermissionStatus.Granted)
            //    {
            //        // Notify user that permission was denied
            //        await Application.Current.MainPage.DisplayAlert("Permission Denied", "Unable to access camera.", "OK");
            //        return;
            //    }

            //    var file = await MediaPicker.CapturePhotoAsync();
            //    await LoadPhotoAsync(file);

            //    async Task LoadPhotoAsync(FileResult photo)
            //    {
            //        if (photo != null)
            //        {
            //            var localFilePath = Path.Combine(FileSystem.AppDataDirectory, photo.FileName);
            //            using (var stream = await photo.OpenReadAsync())
            //            using (var newStream = File.OpenWrite(localFilePath))
            //            {
            //                await stream.CopyToAsync(newStream);
            //            }

            //            IsBusy = true;
            //            await UploadImageToFlaskAsync(photo);
            //        }

            //        //PhotoPath = newFile;
            //        //imgTesting.Source = PhotoPath;//Show on the front page
            //    }
            //    //await Navigation.PushAsync(new AddZone());
            //    //await Navigation.PushAsync(new TestMenu());
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex);
            //}
            //finally
            //{
            //    _semaphoreSlim.Release();
            //}
        }

        private static readonly HttpClient httpClient = new();
        private readonly string username = "your_username";
        private readonly string password = "your_password";

        private static void SetBasicAuth(string user, string pass)
        {
            var authToken = Encoding.ASCII.GetBytes($"{user}:{pass}");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
        }

        public async Task<string> UploadFileAsync(string filePath)
        {
            SetBasicAuth(username, password);

            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(File.OpenRead(filePath));
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
            content.Add(fileContent, "file", Path.GetFileName(filePath));

            var response = await httpClient.PostAsync("http://192.168.4.90:5000/api/upload", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return responseContent;
        }

        public async Task UploadImageToFlaskAsync(FileResult photo)
        {
            if (photo == null)
                return;

            var newFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
            using (var stream = await photo.OpenReadAsync())
            using (var newStream = File.OpenWrite(newFilePath))
                await stream.CopyToAsync(newStream);

            var result = await UploadFileAsync(newFilePath);
            Console.WriteLine(result);

            IsBusy = false;
        }

        private async void OnInventoryTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                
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
