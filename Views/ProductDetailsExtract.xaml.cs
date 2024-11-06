using System.Diagnostics;
using System.Threading;
using TSmart.Models;
using CommunityToolkit.Mvvm.Messaging;
using TSmart.Controllers;

namespace TSmart.Views
{
    public partial class ProductDetailsExtract : ContentPage
    {
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);
        private CancellationTokenSource _cancellationTokenSource;

        public ProductDetailsExtract(string data)
        {
            InitializeComponent();
            Title = "Product Details";

            var viewModel = new APIs<ProductDetails>();
            _ = viewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/barcodeSearch/?Barcode={data}", false);
            BindingContext = viewModel;

            StartCountdownTimer();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            WeakReferenceMessenger.Default.Send(new UnregisterMessage());
        }

        private async void OnProductTapped(object sender, SelectedItemChangedEventArgs e)
        {
            //    if (_semaphoreSlim.CurrentCount == 0) return;
            //    await _semaphoreSlim.WaitAsync();
            //    if (e.SelectedItem is ProductDetails selectedProduct)
            //    {
            //        Page? page = new ProductDetailsInput(selectedProduct);
            //        if (page != null)
            //        {
            //            await Navigation.PushAsync(page);
            //        }
            //    }
        }

    private void StartCountdownTimer()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            var token = _cancellationTokenSource.Token;

            Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), token);
                    if (!token.IsCancellationRequested)
                    {
                        // Navigate back if the countdown completes without cancellation
                        await MainThread.InvokeOnMainThreadAsync(async () => await Navigation.PopAsync());
                    }
                }
                catch (TaskCanceledException)
                {
                    // Handle the task cancellation if needed
                }
            }, token);
        }

        private void ResetCountdownTimer()
        {
            _cancellationTokenSource?.Cancel();
            StartCountdownTimer();
        }
    }

}
