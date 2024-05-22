using System.Diagnostics;

namespace TSmart.Views
{
    public partial class InventoryMenu : ContentPage
    {
        public InventoryMenu(string data)
        {
            InitializeComponent();
            lbInventory.Text = data;
        }

        private void OnButtonTapped(object sender, EventArgs e)
        {
        }

        private async void OnBackButtonClicked(object sender, EventArgs e)
        {
            Debug.WriteLine(">>>>>>>>>>> In OnBackButtonPressed <<<<<<<<<<<<");
            await Navigation.PopAsync();
        }
    }

}
