using TSmart.Models;
using System.Diagnostics;
using TSmart.Controllers;

namespace TSmart.Views
{
    public partial class LocationsEditor : ContentPage
    {
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1); 
        private int currentID = 0;

        //public T Model { get; set; }

        public LocationsEditor(string page)
        {
            InitializeComponent();
        }

        private async void OnReprintButtonTapped(object sender, EventArgs e)
        {
            if (_semaphoreSlim.CurrentCount == 0) return;
            await _semaphoreSlim.WaitAsync();

            try
            {
                var printParameters = new PrintLabels.Print25_00x25_00LabelParameters();

                if (sender is View tappedElement)
                {
                    if (Title == "Zones")
                    {
                        if (tappedElement.BindingContext is LocationZone selectedZone)
                        {
                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                            {
                                NumberOfCopies = 1,
                                PrintSpeed = 10,
                                PrintDarkness = 12,
                                UUID = selectedZone.Zone_uuid,
                                Code = selectedZone.Zone_code
                            };
                        }
                    }
                    else if (Title == "Areas")
                    {
                        if (tappedElement.BindingContext is LocationArea selectedArea)
                        {
                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                            {
                                NumberOfCopies = 1,
                                PrintSpeed = 10,
                                PrintDarkness = 12,
                                UUID = selectedArea.Area_uuid,
                                Code = selectedArea.Area_code
                            };
                        }
                    }
                    else if (Title == "Levels")
                    {
                        if (tappedElement.BindingContext is LocationLevel selectedLevel)
                        {
                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                            {
                                NumberOfCopies = 1,
                                PrintSpeed = 10,
                                PrintDarkness = 12,
                                UUID = selectedLevel.Level_uuid,
                                Code = selectedLevel.Level_code
                            };
                        }
                    }
                    else if (Title == "Containers")
                    {
                        if (tappedElement.BindingContext is LocationContainer selectedContainer)
                        {
                            printParameters = new PrintLabels.Print25_00x25_00LabelParameters
                            {
                                NumberOfCopies = 1,
                                PrintSpeed = 10,
                                PrintDarkness = 12,
                                UUID = selectedContainer.Container_uuid,
                                Code = selectedContainer.Container_code
                            };
                        }
                    }
                    PrintLabels.Print25_00x25_00Label(printParameters);
                }                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                _semaphoreSlim.Release();
            }
        }
    }
}