using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TSmart.Models
{
    public class ProcessMode
    {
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
                }
            }
        }
    }

    public class LocationZone : INotifyPropertyChanged
    {
        private int? zone_id;
        private string? zone_code;
        private string? description;
        private bool? movable;
        private string? uuid;
        private string? imagePath;
        private string? imageName;
        private string? imageUrl;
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
        public string? ImagePath
        {
            get => imagePath;
            set
            {
                if (imagePath != value)
                {
                    imagePath = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ImageName
        {
            get => imageName;
            set
            {
                if (imageName != value)
                {
                    imageName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ImageUrl
        {
            get => imageUrl;
            set
            {
                if (imageUrl != value)
                {
                    imageUrl = value;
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

    public class LocationArea : INotifyPropertyChanged
    {
        private int? zone_id;
        private int? area_id;
        private string? zone_code;
        private string? area_code;
        private string? description;
        private bool? movable;
        private string? uuid;
        private string? imagePath;
        private string? imageName;
        private string? imageUrl;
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

        public int? Area_id
        {
            get => area_id;
            set
            {
                if (area_id != value)
                {
                    area_id = value;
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

        public string? Area_code
        {
            get => area_code;
            set
            {
                if (area_code != value)
                {
                    area_code = value;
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

        public string? ImagePath
        {
            get => imagePath;
            set
            {
                if (imagePath != value)
                {
                    imagePath = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ImageName
        {
            get => imageName;
            set
            {
                if (imageName != value)
                {
                    imageName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ImageUrl
        {
            get => imageUrl;
            set
            {
                if (imageUrl != value)
                {
                    imageUrl = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class LocationLevel : INotifyPropertyChanged
    {
        private int? area_id;
        private int? level_id;
        private string? zone_code;
        private string? area_code;
        private string? level_code;
        private string? description;
        private bool? movable;
        private string? uuid;
        private string? imagePath;
        private string? imageName;
        private string? imageUrl;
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

        public int? Area_id
        {
            get => area_id;
            set
            {
                if (area_id != value)
                {
                    area_id = value;
                    OnPropertyChanged();
                }
            }
        }

        public int? Level_id
        {
            get => level_id;
            set
            {
                if (level_id != value)
                {
                    level_id = value;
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

        public string? Area_code
        {
            get => area_code;
            set
            {
                if (area_code != value)
                {
                    area_code = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Level_code
        {
            get => level_code;
            set
            {
                if (level_code != value)
                {
                    level_code = value;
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

        public string? ImagePath
        {
            get => imagePath;
            set
            {
                if (imagePath != value)
                {
                    imagePath = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ImageName
        {
            get => imageName;
            set
            {
                if (imageName != value)
                {
                    imageName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ImageUrl
        {
            get => imageUrl;
            set
            {
                if (imageUrl != value)
                {
                    imageUrl = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class LocationContainer : INotifyPropertyChanged
    {
        private int? level_id;
        private int? container_id;
        private string? zone_code;
        private string? area_code;
        private string? level_code;
        private string? container_code;
        private string? description;
        private bool? movable;
        private string? uuid;
        private string? imagePath;
        private string? imageName;
        private string? imageUrl;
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

        public int? Level_id
        {
            get => level_id;
            set
            {
                if (level_id != value)
                {
                    level_id = value;
                    OnPropertyChanged();
                }
            }
        }

        public int? Container_id
        {
            get => container_id;
            set
            {
                if (container_id != value)
                {
                    container_id = value;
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

        public string? Area_code
        {
            get => area_code;
            set
            {
                if (area_code != value)
                {
                    area_code = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Level_code
        {
            get => level_code;
            set
            {
                if (level_code != value)
                {
                    level_code = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Container_code
        {
            get => container_code;
            set
            {
                if (container_code != value)
                {
                    container_code = value;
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

        public string? ImagePath
        {
            get => imagePath;
            set
            {
                if (imagePath != value)
                {
                    imagePath = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ImageName
        {
            get => imageName;
            set
            {
                if (imageName != value)
                {
                    imageName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ImageUrl
        {
            get => imageUrl;
            set
            {
                if (imageUrl != value)
                {
                    imageUrl = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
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
