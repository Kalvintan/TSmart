using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSmart.Models
{
    public partial class SettingsView
    {
        public required string SettingImage { get; set; }
        public required string SettingTitle { get; set; }
        public required string SettingDescription { get; set; }
    }

    public class SettingsViewModel
    {
        public ObservableCollection<SettingsView> Settings { get; set; }

        public SettingsViewModel()
        {
            Settings =
                [
                    new SettingsView { SettingImage = "profile.png", SettingTitle = "Profile", SettingDescription = "Manage your profile settings" },
                    new SettingsView { SettingImage = "location.png", SettingTitle = "Location", SettingDescription = "Set your preferred locations" },
                    new SettingsView { SettingImage = "theme.png", SettingTitle = "Theme", SettingDescription = "Customize the application theme" },
                    new SettingsView { SettingImage = "printer.png", SettingTitle = "Printer", SettingDescription = "Configure your printer settings" },
                    new SettingsView { SettingImage = "about.png", SettingTitle = "About", SettingDescription = "Learn more about this application" },
                    new SettingsView { SettingImage = "logout.png", SettingTitle = "Log Out", SettingDescription = "Sign out of the application" }
                ];
        }
    }
}
