using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace TSmart.Models
{

    public partial class ProductDetails
    {
        private string? company;
        private string? product_Name;
        private ProductWeightVolumeDetails? productWeightVolumeDetails;
        private string? image;
        private DateTime? purchaseDate;
        private DateTime? expiredDate;

        public string? Company { get => company; set => company = value; }
        public string? Product_Name { get => product_Name; set => product_Name = value; }

        [JsonProperty("product_weight_volume_details")]
        public ProductWeightVolumeDetails? ProductWeightVolumeDetails { get => productWeightVolumeDetails; set => productWeightVolumeDetails = value; }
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

        [JsonProperty("details")]
        public string? Details { get => details; set => details = value; }

        [JsonProperty("items_per_pack")]
        public int? ItemsPerPack { get => itemsPerPack; set => itemsPerPack = value; }

        [JsonProperty("individual_weight_volume_number")]
        public int? IndividualWeightVolumeNumber { get => individualWeightVolumeNumber; set => individualWeightVolumeNumber = value; }

        [JsonProperty("individual_weight_volume_unit")]
        public string? IndividualWeightVolumeUnit { get => individualWeightVolumeUnit; set => individualWeightVolumeUnit = value; }

        [JsonProperty("total_weight_volume_number")]
        public string? TotalWeightVolumeNumber { get => totalWeightVolumeNumber; set => totalWeightVolumeNumber = value; }

        [JsonProperty("total_weight_volume_unit")]
        public string? TotalWeightVolumeUnit { get => totalWeightVolumeUnit; set => totalWeightVolumeUnit = value; }
    }

    public partial class ProductBrands
    {
        private int? brand_id;
        private string? brand_name;

        public int? Brand_id { get => brand_id; set => brand_id = value; }
        public string? Brand_name { get => brand_name; set => brand_name = value; }
    }

    public partial class ProductCategories
    {
        private int? category_id;
        private string? category_name;

        public int? Category_id { get => category_id; set => category_id = value; }
        public string? Category_name { get => category_name; set => category_name = value; }
    }

    public partial class ProductVendors
    {
        private int? vendor_id;
        private string? vendor_name;

        public int? Vendor_id { get => vendor_id; set => vendor_id = value; }
        public string? Vendor_name { get => vendor_name; set => vendor_name = value; }
    }

    public partial class ProductUnits
    {
        private int? unit_id;
        private string? unit_name;
        private string? unit_symbol;
        private string? unit_type;

        public int? Unit_id { get => unit_id; set => unit_id = value; }
        public string? Unit_name { get => unit_name; set => unit_name = value; }
        public string? Unit_symbol { get => unit_symbol; set => unit_symbol = value; }
        public string? Unit_type { get => unit_type; set => unit_type = value; }
    }
}
