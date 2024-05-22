using System.Collections.ObjectModel;

namespace TSmart.Models
{
    public partial class LocationZone
    {
        public int? Zone_id { get; set; }
        public string? Zone_code { get; set; }
        public string? Zone_description { get; set; }
        public bool? Zone_movable { get; set; }
        public string? Zone_uuid { get; set; }
    }

    public partial class LocationArea
    {
        public int? Zone_id { get; set; }
        public int? Area_id { get; set; }
        public string? Zone_code { get; set; }
        public string? Area_code { get; set; }
        public string? Area_description { get; set; }
        public bool? Area_movable { get; set; }
        public string? Area_uuid { get; set; }
    }

    public partial class LocationLevel
    {
        public int? Zone_id { get; set; }
        public int? Area_id { get; set; }
        public int? Level_id { get; set; }
        public string? Zone_code { get; set; }
        public string? Area_code { get; set; }
        public string? Level_code { get; set; }
        public string? Level_description { get; set; }
        public bool? Level_movable { get; set; }
        public string? Level_uuid { get; set; }
    }

    public partial class LocationContainer
    {
        public int? Zone_id { get; set; }
        public int? Area_id { get; set; }
        public int? Level_id { get; set; }
        public int? Container_id { get; set; }
        public string? Zone_code { get; set; }
        public string? Area_code { get; set; }
        public string? Level_code { get; set; }
        public string? Container_code { get; set; }
        public string? Container_description { get; set; }
        public bool? Container_movable { get; set; }
        public string? Container_uuid { get; set; }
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

    public partial class Settings
    {
        public required string SettingImage { get; set; }
        public required string SettingTitle { get; set; }
        public required string SettingDescription { get; set; }
    }

    public class SettingsViewModel
    {
        public ObservableCollection<Settings> Settings { get; set; }

        public SettingsViewModel()
        {
            Settings =
        [
            new Settings { SettingImage = "profile.png", SettingTitle = "Profile", SettingDescription = "Manage your profile settings" },
            new Settings { SettingImage = "location.png", SettingTitle = "Location", SettingDescription = "Set your preferred locations" },
            new Settings { SettingImage = "theme.png", SettingTitle = "Theme", SettingDescription = "Customize the application theme" },
            new Settings { SettingImage = "printer.png", SettingTitle = "Printer", SettingDescription = "Configure your printer settings" },
            new Settings { SettingImage = "about.png", SettingTitle = "About", SettingDescription = "Learn more about this application" },
            new Settings { SettingImage = "logout.png", SettingTitle = "Log Out", SettingDescription = "Sign out of the application" }
        ];
        }
    }
}
