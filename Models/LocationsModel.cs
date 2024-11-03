using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TSmart.Models
{
    public static class UrlHelper
    {
        private const string BaseUrl = "http://192.168.4.130:8090/images/locations";

        public static string? GenerateImageUrl(string? imageName, int width = 800, int height = 600, int quality = 50)
        {
            if (string.IsNullOrEmpty(imageName))
            {
                return null;
            }

            return $"{BaseUrl}{imageName}?w={width}&h={height}&q={quality}";
        }
    }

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
        private int? zoneID;
        private string? zoneCode;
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

        public int? ZoneID
        {
            get => zoneID;
            set
            {
                if (zoneID != value)
                {
                    zoneID = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? ZoneCode
        {
            get => zoneCode;
            set
            {
                if (zoneCode != value)
                {
                    zoneCode = value;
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
                    ImageUrl = UrlHelper.GenerateImageUrl(imageName);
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
        private int? zoneID;
        private int? areaID;
        private string? zoneCode;
        private string? areaCode;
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

        public int? ZoneID
        {
            get => zoneID;
            set
            {
                if (zoneID != value)
                {
                    zoneID = value;
                    OnPropertyChanged();
                }
            }
        }

        public int? AreaID
        {
            get => areaID;
            set
            {
                if (areaID != value)
                {
                    areaID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ZoneCode
        {
            get => zoneCode;
            set
            {
                if (zoneCode != value)
                {
                    zoneCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? AreaCode
        {
            get => areaCode;
            set
            {
                if (areaCode != value)
                {
                    areaCode = value;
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
                    ImageUrl = UrlHelper.GenerateImageUrl(imageName);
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
        private int? areaID;
        private int? levelID;
        private string? zoneCode;
        private string? areaCode;
        private string? levelCode;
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

        public int? AreaID
        {
            get => areaID;
            set
            {
                if (areaID != value)
                {
                    areaID = value;
                    OnPropertyChanged();
                }
            }
        }

        public int? LevelID
        {
            get => levelID;
            set
            {
                if (levelID != value)
                {
                    levelID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ZoneCode
        {
            get => zoneCode;
            set
            {
                if (zoneCode != value)
                {
                    zoneCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? AreaCode
        {
            get => areaCode;
            set
            {
                if (areaCode != value)
                {
                    areaCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? LevelCode
        {
            get => levelCode;
            set
            {
                if (levelCode != value)
                {
                    levelCode = value;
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
                    ImageUrl = UrlHelper.GenerateImageUrl(imageName);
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
        private int? levelID;
        private int? containerID;
        private string? zoneCode;
        private string? areaCode;
        private string? levelCode;
        private string? containerCode;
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

        public int? LevelID
        {
            get => levelID;
            set
            {
                if (levelID != value)
                {
                    levelID = value;
                    OnPropertyChanged();
                }
            }
        }

        public int? ContainerID
        {
            get => containerID;
            set
            {
                if (containerID != value)
                {
                    containerID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ZoneCode
        {
            get => zoneCode;
            set
            {
                if (zoneCode != value)
                {
                    zoneCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? AreaCode
        {
            get => areaCode;
            set
            {
                if (areaCode != value)
                {
                    areaCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? LevelCode
        {
            get => levelCode;
            set
            {
                if (levelCode != value)
                {
                    levelCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? ContainerCode
        {
            get => containerCode;
            set
            {
                if (containerCode != value)
                {
                    containerCode = value;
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
                    ImageUrl = UrlHelper.GenerateImageUrl(imageName);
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
