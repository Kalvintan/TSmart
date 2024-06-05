using DevExpress.Maui.Editors;
using TSmart.Models;
using TSmart.ViewModels;

namespace TSmart.Views
{
    public partial class ProductDetailsInput : ContentPage
    {
        private readonly APIs<ProductBrands> _brandApi;
        private readonly APIs<ProductCategories> _categoryApi;
        private readonly APIs<ProductVendors> _vendorApi;
        private readonly APIs<ProductUnits> _unitApi;

        private static readonly HttpClient httpClient = new();
        private readonly string username = "your_username";
        private readonly string password = "your_password";

        public DateTime CurrentDate { get; } = DateTime.Today;

        public ProductDetailsInput(ProductDetails selectedProduct)
        {
            InitializeComponent();

            Title = "Product Details";

            var viewModel = new ProductDetailsViewModel
            {
                ProductName = selectedProduct.Product_Name,
                Image = selectedProduct.Image,
                ProductWeightVolumeDetails = selectedProduct.ProductWeightVolumeDetails,
                PurchaseDate = selectedProduct.PurchaseDate ?? DateTime.Today, // Default to today if null
                ExpiredDate = selectedProduct.ExpiredDate ?? DateTime.Today.AddDays(1) // Default to tomorrow if null
            };

            _brandApi = new APIs<ProductBrands>(httpClient, username, password);
            _categoryApi = new APIs<ProductCategories>(httpClient, username, password);
            _vendorApi = new APIs<ProductVendors>(httpClient, username, password);
            _unitApi = new APIs<ProductUnits>(httpClient, username, password);

            _ = viewModel.LoadDataAsync(_brandApi, _categoryApi, _vendorApi, _unitApi);
            BindingContext = viewModel;
        }

        private void textEdit_Focused(object sender, FocusEventArgs e)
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
