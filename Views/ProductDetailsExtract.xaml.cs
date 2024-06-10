using System.Diagnostics;
using System.Threading;
using TSmart.Models;

namespace TSmart.Views
{
    public partial class ProductDetailsExtract : ContentPage
    {
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);

        public ProductDetailsExtract(string data)
        {
            InitializeComponent();

            string host = "http://192.168.4.90";
            string port = "11001";

            var viewModel = new APIs<ProductDetails>();
            _ = viewModel.LoadDataAsync($"{host}:{port}/api/product_search?Barcode={data}");

            Title = "Product Details";
            BindingContext = viewModel; 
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

        private async Task OnBackButtonClicked(object sender, EventArgs e)
        {
            Debug.WriteLine(">>>>>>>>>>> In OnBackButtonPressed <<<<<<<<<<<<");
            await Navigation.PopAsync();
        }
    }

}
