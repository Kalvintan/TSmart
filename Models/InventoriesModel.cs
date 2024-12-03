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
        private const string BaseUrl = "http://192.168.4.130:8090/images/locations/";

        private long? barcode;
        private Brands? brand;
        private Categories? category;
        private List<string>? images;
        private string? nameEN;
        private WeightVolumeDetails? weightVolumeDetails;

        [JsonProperty("barcode")]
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
        [JsonProperty("brand")]
        public Brands? Brand
        {
            get => brand;
            set
            {
                if (brand != value)
                {
                    brand = value;
                    OnPropertyChanged();
                }
            }
        }
        [JsonProperty("category")]
        public Categories? Category
        {
            get => category;
            set
            {
                if (category != value)
                {
                    category = value;
                    OnPropertyChanged();
                }
            }
        }
        [JsonProperty("images")]
        public List<string>? Images
        {
            get => images;
            set
            {
                if (images != value)
                {
                    images = value;
                    OnPropertyChanged();
                }
            }
        }
        [JsonProperty("nameEN")]
        public string? NameEN
        {
            get => nameEN;
            set
            {
                if (nameEN != value)
                {
                    nameEN = value;
                    OnPropertyChanged();
                }
            }
        }
        [JsonProperty("weightVolumeDetails")]
        public WeightVolumeDetails? WeightVolumeDetails 
        { 
            get => weightVolumeDetails; 
            set
            {
                if (weightVolumeDetails != value)
                {
                    weightVolumeDetails = value;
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

    public class WeightVolumeDetails : INotifyPropertyChanged
    {
        private int? quantityPerPack;
        private int? unitSize;
        private Units? unit;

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
        public Units? Unit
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

    public class Brands : INotifyPropertyChanged
    {
        private int? id;
        private string? name;
        private string? status;

        [JsonProperty("id")]
        public int? BrandID
        { 
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("name")]
        public string? BrandName
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("status")]
        public string? BrandStatus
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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Categories : INotifyPropertyChanged
    {
        private int? id;
        private string? name;
        private string? status;

        [JsonProperty("id")]
        public int? CategoryID
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("name")]
        public string? CategoryName
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("status")]
        public string? CategoryStatus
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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Vendors : INotifyPropertyChanged
    {
        private int? id;
        private string? name;

        [JsonProperty("id")]
        public int? VendorID
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("name")]
        public string? VendorName
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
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

    public class Units : INotifyPropertyChanged
    {
        private int? id;
        private string? name;
        private string? symbol;
        private string? type;

        public int? UnitID
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? UnitName
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? UnitSymbol
        { 
            get => symbol;
            set
            {
                if (symbol != value)
                {
                    symbol = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? UnitType
        { 
            get => type; 
            set
            {
                if (type != value)
                {
                    type = value;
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
