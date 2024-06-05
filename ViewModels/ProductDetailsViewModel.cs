using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TSmart.Models;

namespace TSmart.ViewModels
{
    public class ProductDetailsViewModel : INotifyPropertyChanged
    {
        private DateTime? purchaseDate;
        private DateTime? expiredDate;
        private string errorMessage;
        private string productName;
        private string image;
        private ProductWeightVolumeDetails productWeightVolumeDetails;

        private List<ProductBrands> _brands;
        private List<ProductCategories> _categories;
        private List<ProductVendors> _vendors;
        private List<ProductUnits> _units;

        public ProductDetailsViewModel()
        {
            PurchaseDate = DateTime.Today;
            ExpiredDate = DateTime.Today.AddDays(1);
            SaveCommand = new Command(OnSave);
        }

        public string ProductName
        {
            get => productName;
            set
            {
                if (productName != value)
                {
                    productName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Image
        {
            get => image;
            set
            {
                if (image != value)
                {
                    image = value;
                    OnPropertyChanged();
                }
            }
        }

        public ProductWeightVolumeDetails ProductWeightVolumeDetails
        {
            get => productWeightVolumeDetails;
            set
            {
                if (productWeightVolumeDetails != value)
                {
                    productWeightVolumeDetails = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime? PurchaseDate
        {
            get => purchaseDate;
            set
            {
                if (purchaseDate != value)
                {
                    purchaseDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime? ExpiredDate
        {
            get => expiredDate;
            set
            {
                if (expiredDate != value)
                {
                    expiredDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public List<ProductBrands> Brands
        {
            get => _brands;
            set
            {
                _brands = value;
                OnPropertyChanged();
            }
        }

        public List<ProductCategories> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged();
            }
        }

        public List<ProductVendors> Vendors
        {
            get => _vendors;
            set
            {
                _vendors = value;
                OnPropertyChanged();
            }
        }

        public List<ProductUnits> Units
        {
            get => _units;
            set
            {
                _units = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => errorMessage;
            set
            {
                if (errorMessage != value)
                {
                    errorMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SaveCommand { get; }

        private void OnSave()
        {
            if (string.IsNullOrEmpty(ProductName))
            {
                ErrorMessage = "Product name must be entered.";
                return;
            }

            if (!PurchaseDate.HasValue)
            {
                ErrorMessage = "Purchase date must be entered.";
                return;
            }

            if (!ExpiredDate.HasValue)
            {
                ErrorMessage = "Expired date must be entered.";
                return;
            }

            if (ExpiredDate.Value <= PurchaseDate.Value)
            {
                ErrorMessage = "Expired date must be later than purchase date.";
                return;
            }

            if (PurchaseDate.Value > DateTime.Today)
            {
                ErrorMessage = "Purchase date cannot be in the future.";
                return;
            }

            // If all validations pass, clear the error message
            ErrorMessage = string.Empty;
            // Save logic here
        }

        public async Task LoadDataAsync(APIs<ProductBrands> brandApi, APIs<ProductCategories> categoryApi, APIs<ProductVendors> vendorApi, APIs<ProductUnits> unitApi)
        {
            await brandApi.LoadDataAsync("http://192.168.4.90:11000/api/brands");
            await categoryApi.LoadDataAsync("http://192.168.4.90:11000/api/categories");
            await vendorApi.LoadDataAsync("http://192.168.4.90:11000/api/vendors");
            await unitApi.LoadDataAsync("http://192.168.4.90:11000/api/units");

            Brands = new List<ProductBrands>(brandApi.Records);
            Categories = new List<ProductCategories>(categoryApi.Records);
            Vendors = new List<ProductVendors>(vendorApi.Records);
            Units = new List<ProductUnits>(unitApi.Records);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
