using System.Diagnostics;
using TSmart.Models;

namespace TSmart.Views
{
    public partial class InventoryMenu : ContentPage
    {
        private static readonly HttpClient httpClient = new();
        private readonly string username = "your_username";
        private readonly string password = "your_password";

        public InventoryMenu(string data)
        {
            InitializeComponent();

            Title = "Product Details";
            var zoneViewModel = new InventoriesView<ProductDetails>(httpClient, username, password);
            BindingContext = zoneViewModel;
            _ = zoneViewModel.LoadDataAsync($"http://192.168.4.90:5000/api/product_search?Barcode={data}");
        }

        private void OnProductTapped(object sender, EventArgs e)
        {

        }

        private async void OnBackButtonClicked(object sender, EventArgs e)
        {
            Debug.WriteLine(">>>>>>>>>>> In OnBackButtonPressed <<<<<<<<<<<<");
            await Navigation.PopAsync();
        }
    }

}
