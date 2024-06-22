using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TSmart.Models
{
    public class LocationZone : INotifyPropertyChanged
    {
        private int? zone_id;
        private string? zone_code;
        private string? description;
        private bool? movable;
        private string? uuid;
        private string? image;

        public int? Zone_id
        {
            get => zone_id;
            set
            {
                if (zone_id != value)
                {
                    zone_id = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? Zone_code
        {
            get => zone_code;
            set
            {
                if (zone_code != value)
                {
                    zone_code = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? Description
        {
            get => description;
            set
            {
                if (description != value)
                {
                    description = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool? Movable
        {
            get => movable;
            set
            {
                if (movable != value)
                {
                    movable = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? UUID
        {
            get => uuid;
            set
            {
                if (uuid != value)
                {
                    uuid = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? Image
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

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public partial class LocationArea
    {
        public int? Area_id { get; set; }
        public string? Zone_code { get; set; }
        public string? Area_code { get; set; }
        public string? Description { get; set; }
        public bool? Movable { get; set; }
        public string? UUID { get; set; }
        public string? Image { get; set; }
    }

    public partial class LocationLevel
    {
        public int? Level_id { get; set; }
        public string? Zone_code { get; set; }
        public string? Area_code { get; set; }
        public string? Level_code { get; set; }
        public string? Description { get; set; }
        public bool? Movable { get; set; }
        public string? UUID { get; set; }
        public string? Image { get; set; }    
    }

    public partial class LocationContainer
    {
        public int? Container_id { get; set; }
        public string? Zone_code { get; set; }
        public string? Area_code { get; set; }
        public string? Level_code { get; set; }
        public string? Container_code { get; set; }
        public string? Description { get; set; }
        public bool? Movable { get; set; }
        public string? UUID { get; set; }
        public string? Image { get; set; }
    }

    public partial class LocationModel
    {
        public int? Location_id { get; set; }
        public string? Zone_code { get; set; }
        public string? Area_code { get; set; }
        public string? Level_code { get; set; }
        public string? Container_code { get; set; }
        public string? Description { get; set; }
        public bool? Movable { get; set; }
        public string? UUID { get; set; }
    }

    public class MyTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? ModelATemplate { get; set; }
        public DataTemplate? ModelBTemplate { get; set; }
        public DataTemplate? ModelCTemplate { get; set; }
        public DataTemplate? ModelDTemplate { get; set; }

        protected override DataTemplate? OnSelectTemplate(object item, BindableObject container)
        {
            if (item == null)
                return null;

            return item switch
            {
                LocationZone _ => ModelATemplate,
                LocationArea _ => ModelBTemplate,
                LocationLevel _ => ModelCTemplate,
                LocationContainer _ => ModelDTemplate,
                _ => throw new NotImplementedException("No template defined for this type of object")
            };
        }
    }
}
