using CommunityToolkit.Mvvm.Messaging;
using System.Net.Http.Headers;
using System.Text;
using TSmart.Controllers;
using TSmart.Models;

namespace TSmart.Views
{
    public partial class DashboardPage : ContentPage
    {
        public string? PhotoPath { get; set; } = null;
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);

        public DashboardPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            WeakReferenceMessenger.Default.Register<OpenInventoryMenuMessage>(this, OnOpenInventoryMenuMessageReceived);
            WeakReferenceMessenger.Default.Register<UnregisterMessage>(this, (recipient, message) =>
            {
                WeakReferenceMessenger.Default.Unregister<OpenInventoryMenuMessage>(this);
            });
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            WeakReferenceMessenger.Default.Unregister<OpenInventoryMenuMessage>(this);
            WeakReferenceMessenger.Default.Unregister<UnregisterMessage>(this);
        }

        private void OnOpenInventoryMenuMessageReceived(object recipient, OpenInventoryMenuMessage message)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new ProductDetailsInput(message.Result));
            });
        }

        private async void OnScanXTapped(object sender, EventArgs e)
        {
            //var printParameters = new PrintLabels.Print25_00x25_00LabelParameters();
            //Guid newUuid = UUID7Generator.NewUuid7();
            //printParameters = new PrintLabels.Print25_00x25_00LabelParameters
            //{
            //    NumberOfCopies = 1,
            //    PrintSpeed = 10,
            //    PrintDarkness = 12,
            //    UUID = newUuid.ToString("N").ToUpper(),
            //    Code = "ZON99"
            //};
            //PrintLabels.Print25_00x25_00Label(printParameters);

            
            ProductDetails test = new()
            {
                Status = "success",
                Data = new ProductDetailsData
                {
                    Barcode = 8001250120410,
                    Brand = new Brands
                    {
                        BrandID = 1,
                        BrandName = "Test Brand"
                    },
                    Category = new Categories
                    {
                        CategoryID = 1,
                        CategoryName = "Test Category"
                    },
                    Images = ["test.png"],
                    NameEN = "Test Product",
                    //PurchaseDate = DateTime.Now,
                    //ExpiredDate = DateTime.Now.AddMonths(6),
                    WeightVolumeDetails = new WeightVolumeDetails
                    {
                        QuantityPerPack = 1,
                        Unit = new Units
                        {
                            UnitID = 1,
                            UnitSymbol = "kg"
                        }
                    }
                }
            };

            await Navigation.PushAsync(new ProductDetailsInput("8001250120410"));
        }

        private async void OnEmptyTapped(object sender, EventArgs e)
        {
            string filename = "1f2d290aac494dd0868a28b5186d1159.jpg";  // Change this to the desired filename
            string url = $"http://192.168.4.90:5000/api/download/{filename}";

            //try
            //{
            //    HttpResponseMessage response = await httpClient.GetAsync(url);
            //    if (response.IsSuccessStatusCode)
            //    {
            //        var imageStream = await response.Content.ReadAsStreamAsync();
            //        if (imageStream != null)
            //        {
            //            Stream stream = await response.Content.ReadAsStreamAsync();

            //            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "1f2d290aac494dd0868a28b5186d1159.jpg");

            //            using (FileStream fileStream = File.Create(filePath))
            //            {
            //                await stream.CopyToAsync(fileStream);
            //            }

            //            //var memoryStream = new MemoryStream();
            //            //await imageStream.CopyToAsync(memoryStream);
            //            //memoryStream.Position = 0;

            //            imgTesting.Source = ImageSource.FromFile(filePath);
            //        }
            //        else
            //        {
            //            await DisplayAlert("Error", "Failed to download image.", "OK");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    await DisplayAlert("Error", ex.Message, "OK");
            //}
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

        private async void OnTestTapped(object sender, EventArgs e)
        {
            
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
