using System.Diagnostics;
using TSmart.Models;

namespace TSmart.Views
{
    public partial class SettingsList : ContentPage
    {
        private bool isNavigationInProgress = false;

        public SettingsList()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            BindingContext = new SettingsViewModel();
            SettingsListView.ItemSelected += OnItemSelected;
        }

        private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (isNavigationInProgress)
                return;

            if (e.SelectedItem is SettingsView selectedSetting)
            {
                // Deselect the item
                ((ListView)sender).SelectedItem = null;

                isNavigationInProgress = true;

                Page? page = null;
                // Implement logic based on the selected setting
                switch (selectedSetting.SettingTitle)
                {
                    case "Profile":
                        //page = new PrinterPage();
                        break;
                    case "Location":
                        page = new LocationsList("Zones", null, null, null);
                        Debug.WriteLine("Locations List");
                        break;
                    case "Theme":
                        //page = new PrinterPage();
                        break;
                    case "Printer":
                        //page = new PrinterPage();
                        break;
                    case "About":
                        //page = new PrinterPage();
                        break;
                    case "Log Out":
                        //page = new PrinterPage();
                        break;
                    default:
                        break;
                }

                if (page != null)
                    await Navigation.PushAsync(page);

                isNavigationInProgress = false;
            }

            // Deselect item
            ((ListView)sender).SelectedItem = null;
        }
    }
}
