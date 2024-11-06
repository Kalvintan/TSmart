using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TSmart.Models
{
    public class ProductDetails
    {
        private string? productNameEN;
        private ProductWeightVolumeDetails? productWeightVolumeDetails;
        private List<string>? productImages;
        //private DateTime? purchaseDate;
        //private DateTime? expiredDate;

        public string? ProductNameEN
        {
            get => productNameEN;
            set
            {
                if (productNameEN != value)
                {
                    productNameEN = value;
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
                }
            }
        }
         
        public List<string>? ProductImages 
        { 
            get => productImages; 
            set
            {
                if (productImages != value)
                {
                    productImages = value;
                }
            }
        }

        //public DateTime? PurchaseDate { get => purchaseDate; set => purchaseDate = value; }
        //public DateTime? ExpiredDate { get => expiredDate; set => expiredDate = value; }
    }

    public class ProductWeightVolumeDetails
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
                }
            }
        }
    }

    public class ProductBrands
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
                }
            }
        }
    }

    public class ProductCategories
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
                }
            }
        }
    }

    public class ProductVendors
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
                }
            }
        }
    }

    public class ProductUnits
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
                }
            }
        }
    }
}
