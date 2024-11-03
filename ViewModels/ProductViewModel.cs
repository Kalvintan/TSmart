using System;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TSmart.Models;

namespace TSmart.ViewModels
{
    public class ProductViewModel : INotifyPropertyChanged
    {
        private DateTime? purchaseDate;
        private DateTime? expiredDate;
        private string? errorMessage;
        private string? productName;
        private string? image;
        private ProductWeightVolumeDetails? productWeightVolumeDetails;

        private List<ProductBrands> brands;
        private List<ProductCategories> categories;
        private List<ProductVendors> vendors;
        private List<ProductUnits> units;

        public ProductViewModel()
        {
            //PurchaseDate = DateTime.Today;
            //ExpiredDate = DateTime.Today.AddDays(1);
            SaveCommand = new Command(OnSave);
        }

        public string? ProductName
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

        //public string? Image
        //{
        //    get => image;
        //    set
        //    {
        //        if (image != value)
        //        {
        //            image = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}

        //public ProductWeightVolumeDetails? ProductWeightVolumeDetails
        //{
        //    get => productWeightVolumeDetails;
        //    set
        //    {
        //        if (productWeightVolumeDetails != value)
        //        {
        //            productWeightVolumeDetails = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}

        //public DateTime? PurchaseDate
        //{
        //    get => purchaseDate;
        //    set
        //    {
        //        if (purchaseDate != value)
        //        {
        //            purchaseDate = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}

        //public DateTime? ExpiredDate
        //{
        //    get => expiredDate;
        //    set
        //    {
        //        if (expiredDate != value)
        //        {
        //            expiredDate = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}

        public List<ProductBrands> Brands
        {
            get => brands;
            set
            {
                brands = value;
                OnPropertyChanged();
            }
        }

        public List<ProductCategories> Categories
        {
            get => categories;
            set
            {
                categories = value;
                OnPropertyChanged();
            }
        }

        public List<ProductVendors> Vendors
        {
            get => vendors;
            set
            {
                vendors = value;
                OnPropertyChanged();
            }
        }

        public List<ProductUnits> Units
        {
            get => units;
            set
            {
                units = value;
                OnPropertyChanged();
            }
        }

        public string? ErrorMessage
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

            //if (!PurchaseDate.HasValue)
            //{
            //    ErrorMessage = "Purchase date must be entered.";
            //    return;
            //}

            //if (!ExpiredDate.HasValue)
            //{
            //    ErrorMessage = "Expired date must be entered.";
            //    return;
            //}

            //if (ExpiredDate.Value <= PurchaseDate.Value)
            //{
            //    ErrorMessage = "Expired date must be later than purchase date.";
            //    return;
            //}

            //if (PurchaseDate.Value > DateTime.Today)
            //{
            //    ErrorMessage = "Purchase date cannot be in the future.";
            //    return;
            //}

            // If all validations pass, clear the error message
            ErrorMessage = string.Empty;
            // Save logic here
        }

        public async Task LoadDataAsync()
        {
            var _brandApi = new APIs<ProductBrands>();
            var _categoryApi = new APIs<ProductCategories>();
            var _vendorApi = new APIs<ProductVendors>();
            var _unitApi = new APIs<ProductUnits>();

            await _brandApi.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/brands", false);
            await _categoryApi.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/categories", false);
            await _vendorApi.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/vendors", false);
            await _unitApi.LoadDataAsync($"{AppConfig.Host}:{AppConfig.Port01}/units", false);

            Brands = new List<ProductBrands>(_brandApi.Records);
            Categories = new List<ProductCategories>(_categoryApi.Records);
            Vendors = new List<ProductVendors>(_vendorApi.Records);
            Units = new List<ProductUnits>(_unitApi.Records);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
