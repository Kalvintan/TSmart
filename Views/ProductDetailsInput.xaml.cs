using Microsoft.Maui.Controls;
using TSmart.Models;

namespace TSmart.Views
{
    public partial class ProductDetailsInput : ContentPage
    {
        public DateTime CurrentDate { get; } = DateTime.Today;

        public ProductDetailsInput(ProductDetails selectedProduct)
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void OnSelectImageClicked(object sender, EventArgs e)
        {
            // Implement image selection logic
        }

        private void OnCategorySelected(object sender, EventArgs e)
        {
            //var selectedCategory = (Category)CategoryPicker.SelectedItem;
            // Handle selected category if needed
        }

        private void OnWeightVolumeUnitSelected(object sender, EventArgs e)
        {
            //var selectedUnit = (WeightVolumeUnit)WeightVolumeUnitPicker.SelectedItem;
            // Handle selected unit if needed
        }

        private void OnBrandSelected(object sender, EventArgs e)
        {
            if (BrandPicker.SelectedIndex == -1)
            {
                BrandEntry.IsVisible = true;
            }
            else
            {
                BrandEntry.IsVisible = false;
            }
        }

        private void OnBrandPickerSelectedIndexChanged(object sender, EventArgs e)
        {
            if (BrandPicker.SelectedIndex == -1)
            {
                BrandEntry.IsVisible = true;
            }
            else
            {
                BrandEntry.IsVisible = false;
            }
        }

        private void OnBrandEntryCompleted(object sender, EventArgs e)
        {
        }

        private async void OnSaveButtonClicked(object sender, EventArgs e)
        {

        }
    }
}
