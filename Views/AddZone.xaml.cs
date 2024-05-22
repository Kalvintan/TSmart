using Microsoft.Maui.Controls;
using TSmart.ViewModels;
using TSmart.Models;

namespace TSmart.Views
{
    public partial class AddZone : ContentPage
    {
        public AddZone()
        {
            InitializeComponent();

            // Set the BindingContext to the CameraViewModel
            BindingContext = new CameraViewModel();
        }
    }
}
