using System.Diagnostics;
using System.Threading;
using TSmart.Models;

namespace TSmart.Views
{
    public partial class ProductDetailsExtract : ContentPage
    {
        private static readonly HttpClient httpClient = new();
        private readonly string username = "your_username";
        private readonly string password = "your_password";

        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);

        public ProductDetailsExtract(string data)
        {
            InitializeComponent();

            Title = "Product Details";
            var zoneViewModel = new APIs<ProductDetails>(httpClient, username, password);
            BindingContext = zoneViewModel;
            _ = zoneViewModel.LoadDataAsync($"http://192.168.4.90:11001/api/product_search?Barcode={data}");
        }

        private async void OnProductTapped(object sender, SelectedItemChangedEventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();
            if (e.SelectedItem is ProductDetails selectedProduct)
            {
                Page? page = new ProductDetailsInput(selectedProduct);
                if (page != null)
                {
                    await Navigation.PushAsync(page);
                }
            }
        }

        //protected override void OnNavigatedTo(NavigationEventArgs e)
        //{
        //    // Reattach the event handler
        //    SettingsListView.ItemSelected += OnProductTapped;
        //}

        private async void OnBackButtonClicked(object sender, EventArgs e)
        {
            Debug.WriteLine(">>>>>>>>>>> In OnBackButtonPressed <<<<<<<<<<<<");
            await Navigation.PopAsync();
        }
    }

}
