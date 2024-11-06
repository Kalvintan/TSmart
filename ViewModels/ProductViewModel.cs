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
        public ObservableCollection<ProductBrands> Brands { get; set; } = [];
        public ObservableCollection<ProductCategories> Categories { get; set; } = [];
        public ObservableCollection<ProductVendors> Vendors { get; set; } = [];
        public ObservableCollection<ProductUnits> Units { get; set; } = [];
        public ObservableCollection<ProductDetails> Details { get; set; } = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly APIs<ProductBrands> brandViewModel;
        private readonly APIs<ProductCategories> categoryViewModel;
        private readonly APIs<ProductVendors> vendorViewModel;
        private readonly APIs<ProductUnits> unitViewModel;
        private readonly APIs<ProductDetails> productDetailsViewModel;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ProductViewModel()
        {
            brandViewModel = new APIs<ProductBrands>();
            categoryViewModel = new APIs<ProductCategories>();
            vendorViewModel = new APIs<ProductVendors>();
            unitViewModel = new APIs<ProductUnits>();
            productDetailsViewModel = new APIs<ProductDetails>();
        }

        public async Task LoadDataAsync(string data)
        {
            // Initialize all tasks without awaiting them
            var loadBrandsTask = brandViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/brands/", false);
            var loadCategoriesTask = categoryViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/categories/", false);
            var loadVendorsTask = vendorViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/vendors/", false);
            var loadUnitsTask = unitViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/units/", false);
            var loadProductDetailsTask = productDetailsViewModel.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/barcodeSearch/?Barcode={data}/", false);

            // Await all tasks to complete
            await Task.WhenAll(loadBrandsTask, loadCategoriesTask, loadVendorsTask, loadUnitsTask, loadProductDetailsTask);

            UpdateCollections();
        }

        private void UpdateCollections()
        {
            // Update Brands
            Brands.Clear();
            foreach (var brand in brandViewModel.Records)
            {
                Brands.Add(brand);
            }

            // Update Categories
            Categories.Clear();
            foreach (var category in categoryViewModel.Records)
            {
                Categories.Add(category);
            }

            // Update Vendors
            Vendors.Clear();
            foreach (var vendor in vendorViewModel.Records)
            {
                Vendors.Add(vendor);
            }

            // Update Units
            Units.Clear();
            foreach (var unit in unitViewModel.Records)
            {
                Units.Add(unit);
            }

            // Update Details
            Details.Clear();
            foreach (var detail in productDetailsViewModel.Records)
            {
                Details.Add(detail);
            }
        }

    }
}
