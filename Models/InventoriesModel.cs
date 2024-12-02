using CommunityToolkit.Maui.Converters;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TSmart.Models
{
    public partial class ProductDetails : INotifyPropertyChanged
    {
        private string? status;
        private ProductDetailsData? data;
        private bool? saveMode;
        private bool? editMode;

        public bool? SaveMode
        {
            get => saveMode;
            set
            {
                if (saveMode != value)
                {
                    saveMode = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool? EditMode
        {
            get => editMode;
            set
            {
                if (editMode != value)
                {
                    editMode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Status
        {
            get => status;
            set
            {
                if (status != value)
                {
                    status = value;
                    OnPropertyChanged();
                }
            }
        }

        public ProductDetailsData? Data
        {
            get => data;
            set
            {
                if (data != value)
                {
                    data = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public partial class ProductDetailsData : INotifyPropertyChanged
    {
        private long? barcode;
        private int? brandID;
        private string? brandName;
        private string? brandStatus;
        private int? categoryID;
        private string? categoryName;
        private string? categoryStatus;
        private List<string>? productImages;
        private string? productNameEN;
        private ProductWeightVolumeDetails? productWeightVolumeDetails;
        
        public long? Barcode
        {
            get => barcode;
            set
            {
                if (barcode != value)
                {
                    barcode = value;
                    OnPropertyChanged();
                }
            }
        }
        //public int? CategoryID
        //{
        //    get => categoryID;
        //    set
        //    {
        //        if (categoryID != value)
        //        {
        //            categoryID = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}
        //public string? CategoryName
        //{
        //    get => categoryName;
        //    set
        //    {
        //        if (categoryName != value)
        //        {
        //            categoryName = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}
        //public int? BrandID
        //{
        //    get => brandID;
        //    set
        //    {
        //        if (brandID != value)
        //        {
        //            brandID = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}
        //public string? BrandName
        //{
        //    get => brandName;
        //    set
        //    {
        //        if (brandName != value)
        //        {
        //            brandName = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}
        //public string? BrandStatus 
        //{ 
        //    get => brandStatus;
        //    set
        //    {
        //        if (brandStatus != value)
        //        {
        //            brandStatus = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}
        //public string? CategoryStatus
        //{
        //    get => categoryStatus;
        //    set
        //    {
        //        if (categoryStatus != value)
        //        {
        //            categoryStatus = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}
 
        public List<string>? ProductImages
        {
            get => productImages;
            set
            {
                if (productImages != value)
                {
                    productImages = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? ProductNameEN
        {
            get => productNameEN;
            set
            {
                if (productNameEN != value)
                {
                    productNameEN = value;
                    OnPropertyChanged();
                }
            }
        }
        public ProductWeightVolumeDetails? ProductWeightVolumeDetails 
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
        
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ProductWeightVolumeDetails : INotifyPropertyChanged
    {
        private int? quantityPerPack;
        private int? unitSize;
        private string? unit;

        public int? QuantityPerPack 
        { 
            get => quantityPerPack; 
            set
            {
                if (quantityPerPack != value)
                {
                    quantityPerPack = value;
                    OnPropertyChanged();
                }
            }
        }

        public int? UnitSize
        { 
            get => unitSize; 
            set
            {
                if (unitSize != value)
                {
                    unitSize = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Unit 
        { 
            get => unit; 
            set
            {
                if (unit != value)
                {
                    unit = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ProductBrands : INotifyPropertyChanged
    {
        private int? brandID;
        private string? brandName;

        public int? BrandID
        { 
            get => brandID;
            set
            {
                if (brandID != value)
                {
                    brandID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? BrandName
        {
            get => brandName;
            set
            {
                if (brandName != value)
                {
                    brandName = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ProductCategories : INotifyPropertyChanged
    {
        private int? categoryID;
        private string? categoryName;

        public int? CategoryID
        {
            get => categoryID;
            set
            {
                if (categoryID != value)
                {
                    categoryID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? CategoryName
        {
            get => categoryName;
            set
            {
                if (categoryName != value)
                {
                    categoryName = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ProductVendors : INotifyPropertyChanged
    {
        private int? vendorID;
        private string? vendorName;

        public int? VendorID
        {
            get => vendorID;
            set
            {
                if (vendorID != value)
                {
                    vendorID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? VendorName
        {
            get => vendorName;
            set
            {
                if (vendorName != value)
                {
                    vendorName = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ProductUnits : INotifyPropertyChanged
    {
        private int? unitID;
        private string? unitName;
        private string? unitSymbol;
        private string? unitType;

        public int? UnitID
        {
            get => unitID;
            set
            {
                if (unitID != value)
                {
                    unitID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? UnitName
        {
            get => unitName;
            set
            {
                if (unitName != value)
                {
                    unitName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? UnitSymbol
        { 
            get => unitSymbol;
            set
            {
                if (unitSymbol != value)
                {
                    unitSymbol = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? UnitType
        { 
            get => unitType; 
            set
            {
                if (unitType != value)
                {
                    unitType = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
