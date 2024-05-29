using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace TSmart.Models
{
    public partial class ProductDetails
    {
        public string? Company { get; set; }

        public string? Product_Name { get; set; }

        [JsonProperty("product_weight_volume_details")]
        public ProductWeightVolumeDetails? ProductWeightVolumeDetails { get; set; }

        public string? Image { get; set; }
    }

    public class ProductWeightVolumeDetails
    {
        [JsonProperty("details")]
        public string? Details { get; set; }

        [JsonProperty("items_per_pack")]
        public int? ItemsPerPack { get; set; }

        [JsonProperty("individual_weight_volume_number")]
        public string? IndividualWeightVolumeNumber { get; set; }

        [JsonProperty("individual_weight_volume_unit")]
        public string? IndividualWeightVolumeUnit { get; set; }

        [JsonProperty("total_weight_volume_number")]
        public string? TotalWeightVolumeNumber { get; set; }

        [JsonProperty("total_weight_volume_unit")]
        public string? TotalWeightVolumeUnit { get; set; }
    }
}
