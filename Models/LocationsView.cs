using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TSmart.Models
{
    public class LocationsViewModel : INotifyPropertyChanged
    {
        private bool isListViewVisible;
        private bool isServerNotFound;
        private bool isNoRecordsFound;

        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsListViewVisible
        {
            get => isListViewVisible;
            set
            {
                if (isListViewVisible != value)
                {
                    isListViewVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsServerNotFound
        {
            get => isServerNotFound;
            set
            {
                if (isServerNotFound != value)
                {
                    isServerNotFound = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsNoRecordsFound
        {
            get => isNoRecordsFound;
            set
            {
                if (isNoRecordsFound != value)
                {
                    isNoRecordsFound = value;
                    OnPropertyChanged();
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task LoadDataAsync()
        {
            // Example logic to determine state
            try
            {
                // Simulate server call
                bool serverAvailable = true; // Replace with actual server availability check
                if (!serverAvailable)
                {
                    IsServerNotFound = true;
                    IsListViewVisible = false;
                    IsNoRecordsFound = false;
                }
                else
                {
                    // Simulate data fetch
                    var records = new List<string>(); // Replace with actual data fetch
                    if (records.Count == 0)
                    {
                        IsNoRecordsFound = true;
                        IsListViewVisible = false;
                        IsServerNotFound = false;
                    }
                    else
                    {
                        IsListViewVisible = true;
                        IsNoRecordsFound = false;
                        IsServerNotFound = false;
                        // Set ListView's items source here
                    }
                }
            }
            catch
            {
                IsServerNotFound = true;
                IsListViewVisible = false;
                IsNoRecordsFound = false;
            }
        }
    }
}
