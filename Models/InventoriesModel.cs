using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace TSmart.Models
{

    public partial class ProductDetails
    {
        private string? company;
        private string? productName;
        private ProductWeightVolumeDetails? productWeightVolumeDetails;
        private ProductBrands? brands;
        private string? image;
        private DateTime? purchaseDate;
        private DateTime? expiredDate;

        public string? Company { get => company; set => company = value; }
        public string? ProductName { get => productName; set => productName = value; }

        public ProductWeightVolumeDetails? ProductWeightVolumeDetails { get => productWeightVolumeDetails; set => productWeightVolumeDetails = value; }

        public ProductBrands? Brands { get => brands; set => brands = value; }

        public string? Image { get => image; set => image = value; }

        public DateTime? PurchaseDate { get => purchaseDate; set => purchaseDate = value; }
        public DateTime? ExpiredDate { get => expiredDate; set => expiredDate = value; }
    }

    public class ProductWeightVolumeDetails
    {
        private string? details;
        private int? itemsPerPack;
        private int? individualWeightVolumeNumber;
        private string? individualWeightVolumeUnit;
        private string? totalWeightVolumeNumber;
        private string? totalWeightVolumeUnit;

        public string? Details { get => details; set => details = value; }

        public int? ItemsPerPack { get => itemsPerPack; set => itemsPerPack = value; }

        public int? IndividualWeightVolumeNumber { get => individualWeightVolumeNumber; set => individualWeightVolumeNumber = value; }

        public string? IndividualWeightVolumeUnit { get => individualWeightVolumeUnit; set => individualWeightVolumeUnit = value; }

        public string? TotalWeightVolumeNumber { get => totalWeightVolumeNumber; set => totalWeightVolumeNumber = value; }

        public string? TotalWeightVolumeUnit { get => totalWeightVolumeUnit; set => totalWeightVolumeUnit = value; }
    }

    public partial class ProductBrands
    {
        private int? brandID;
        private string? brandName;

        public int? BrandID { get => brandID; set => brandID = value; }
        public string? BrandName { get => brandName; set => brandName = value; }
    }

    public partial class ProductCategories
    {
        private int? categoryID;
        private string? categoryName;

        public int? CategoryID { get => categoryID; set => categoryID = value; }
        public string? CategoryName { get => categoryName; set => categoryName = value; }
    }

    public partial class ProductVendors
    {
        private int? vendorID;
        private string? vendorName;

        public int? VendorID { get => vendorID; set => vendorID = value; }
        public string? VendorName { get => vendorName; set => vendorName = value; }
    }

    public partial class ProductUnits
    {
        private int? unitID;
        private string? unitName;
        private string? unitSymbol;
        private string? unitType;

        public int? UnitID { get => unitID; set => unitID = value; }
        public string? UnitName { get => unitName; set => unitName = value; }
        public string? UnitSymbol { get => unitSymbol; set => unitSymbol = value; }
        public string? UnitType { get => unitType; set => unitType = value; }
    }
}
