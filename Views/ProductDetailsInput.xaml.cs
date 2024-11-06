using DevExpress.Maui.Editors;
using System.Collections.ObjectModel;
using TSmart.Controllers;
using TSmart.Models;
using TSmart.ViewModels;

namespace TSmart.Views
{
    public partial class ProductDetailsInput : ContentPage
    {
        public DateTime CurrentDate { get; } = DateTime.Today;

        private readonly ProductViewModel viewModel;

        //public ProductDetailsInput(Models.ProductDetails selectedProduct)
        //{
        //    InitializeComponent();

        //    Title = "Product Details";

        //    var viewModel = new ViewModels.ProductDetails
        //    {
        //        ProductName = selectedProduct.ProductName,
        //        Image = selectedProduct.Image,
        //        ProductWeightVolumeDetails = selectedProduct.ProductWeightVolumeDetails,
        //        PurchaseDate = selectedProduct.PurchaseDate ?? CurrentDate, // Default to today if null
        //        ExpiredDate = selectedProduct.ExpiredDate ?? CurrentDate.AddDays(1) // Default to tomorrow if null
        //    };

        //    _ = viewModel.LoadDataAsync();
        //    BindingContext = viewModel;
        //}

        public ProductDetailsInput(string data)
        {
            InitializeComponent();
            Title = "Product Details";

            viewModel = new ProductViewModel();
            BindingContext = viewModel;

            _ = RefreshItemsAsync(data);
        }


        public async Task RefreshItemsAsync(string data)
        {
            await viewModel.LoadDataAsync(data);
        }

        private void TextEdit_Focused(object sender, FocusEventArgs e)
        {
            if (sender is TextEdit textEdit)
            {
                textEdit.Text = null; 
            }
            else if (sender is NumericEdit numericEdit)
            {
                numericEdit.Value = null;

            }
        }

        private void OnNumberEntryFocused(object sender, TextChangedEventArgs e)
        {
            // Ensure only numeric values and no non-numeric characters
            if (!int.TryParse(e.NewTextValue, out int result) || result < 1)
            {
                ((Entry)sender).Text = e.OldTextValue; // Revert to the old value if the new value is not valid
            }
        }

        private void BtnOnMinusClicked(object sender, EventArgs e)
        {
            Vibration.Vibrate(TimeSpan.FromMilliseconds(30));
            if (int.TryParse(txStockAvailable.Value.ToString(), out int number))
            {
                if (number > 1) // Ensure the value does not go below 0
                {
                    number--;
                    txStockAvailable.Value = number;
                }
            }
        }

        private void BtnOnPlusClicked(object sender, EventArgs e)
        {
            Vibration.Vibrate(TimeSpan.FromMilliseconds(30));
            if (int.TryParse(txStockAvailable.Value.ToString(), out int number))
            {
                number++;
                txStockAvailable.Value = number;
            }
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
           
        }

        private void OnBrandPickerSelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void OnBrandEntryCompleted(object sender, EventArgs e)
        {
        }
    }
}
