using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TSmart.Controllers;
using TSmart.Models;
using Microsoft.Maui.Dispatching;

namespace TSmart.ViewModels
{
    public class ProductViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // API handlers
        private readonly APIs<ProductBrands> brandViewModel;
        private readonly APIs<ProductCategories> categoryViewModel;
        private readonly APIs<ProductVendors> vendorViewModel;
        private readonly APIs<ProductUnits> unitViewModel;
        private readonly APIs<ProductDetails> productDetailsViewModel;

        // UI-bound collections
        public ObservableCollection<ProductBrands> Brands { get; set; } = [];
        public ObservableCollection<ProductCategories> Categories { get; set; } = [];
        public ObservableCollection<ProductVendors> Vendors { get; set; } = [];
        public ObservableCollection<ProductUnits> Units { get; set; } = []; 

        // Central IsLoading property
        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        private ProductDetails? _productDetails;
        public ProductDetails? ProductDetails
        {
            get => _productDetails;
            set
            {
                if (_productDetails != value)
                {
                    _productDetails = value;
                    OnPropertyChanged();
                }
            }
        }

        public ProductViewModel()
        {
            brandViewModel = new APIs<ProductBrands>();
            categoryViewModel = new APIs<ProductCategories>();
            vendorViewModel = new APIs<ProductVendors>();
            unitViewModel = new APIs<ProductUnits>();
            productDetailsViewModel = new APIs<ProductDetails>();

            brandViewModel.PropertyChanged += OnAPIPropertyChanged;
            categoryViewModel.PropertyChanged += OnAPIPropertyChanged;
            vendorViewModel.PropertyChanged += OnAPIPropertyChanged;
            unitViewModel.PropertyChanged += OnAPIPropertyChanged;
            productDetailsViewModel.PropertyChanged += OnAPIPropertyChanged;
        }

        private void OnAPIPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(APIs<ProductBrands>.IsBusy) ||
                e.PropertyName == nameof(APIs<ProductCategories>.IsBusy) ||
                e.PropertyName == nameof(APIs<ProductVendors>.IsBusy) ||
                e.PropertyName == nameof(APIs<ProductUnits>.IsBusy) ||
                e.PropertyName == nameof(APIs<ProductDetails>.IsBusy))
            {
                // Update IsLoading based on the busy states of all APIs
                IsLoading = brandViewModel.IsBusy ||
                            categoryViewModel.IsBusy ||
                            vendorViewModel.IsBusy ||
                            unitViewModel.IsBusy ||
                            productDetailsViewModel.IsBusy;
            }
        }

        public async Task LoadDataAsync(string data)
        {
            try
            {
                // Initialize all tasks without awaiting them
                var loadBrandsTask = brandViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/brands/", false);
                var loadCategoriesTask = categoryViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/categories/", false);
                var loadVendorsTask = vendorViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/vendors/", false);
                var loadUnitsTask = unitViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/units/", false);
                var loadProductDetailsTask = productDetailsViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/barcodeSearch/?Barcode={data}", false);

                // Await all tasks to complete
                await Task.WhenAll(loadBrandsTask, loadCategoriesTask, loadVendorsTask, loadUnitsTask, loadProductDetailsTask);     
                
                UpdateCollections();
            }
            catch (Exception ex)
            {
                // Handle exceptions gracefully
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private void UpdateCollections()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                // Update Brands
                Brands.Clear();
                foreach (var brand in brandViewModel.Records)
                    Brands.Add(brand);

                // Update Categories
                Categories.Clear();
                foreach (var category in categoryViewModel.Records)
                    Categories.Add(category);

                // Update Vendors
                Vendors.Clear();
                foreach (var vendor in vendorViewModel.Records)
                    Vendors.Add(vendor);

                // Update Units
                Units.Clear();
                foreach (var unit in unitViewModel.Records)
                    Units.Add(unit);


                ProductDetails = productDetailsViewModel.Records.FirstOrDefault();
            });
        }

    }
}
