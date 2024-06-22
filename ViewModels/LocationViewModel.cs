using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TSmart.Models;

namespace TSmart.ViewModels
{
    public class LocationViewModel : INotifyPropertyChanged
    {
        private readonly APIs<LocationZone> _zoneApi;
        private readonly APIs<LocationArea> _areaApi;
        private readonly APIs<LocationLevel> _levelApi;
        private readonly APIs<LocationContainer> _containerApi;

        private ObservableCollection<LocationZone> _zones;
        private ObservableCollection<LocationArea> _areas;
        private ObservableCollection<LocationLevel> _levels;
        private ObservableCollection<LocationContainer> _containers;
        private ObservableCollection<LocationModel> _locations;

        public LocationViewModel()
        {
            _zoneApi = new APIs<LocationZone>();
            _areaApi = new APIs<LocationArea>();
            _levelApi = new APIs<LocationLevel>();
            _containerApi = new APIs<LocationContainer>();

            // Initialize collections and load data as needed
            _zones = new ObservableCollection<LocationZone>();
            _areas = new ObservableCollection<LocationArea>();
            _levels = new ObservableCollection<LocationLevel>();
            _containers = new ObservableCollection<LocationContainer>();
            _locations = new ObservableCollection<LocationModel>();
        }

        public ObservableCollection<LocationZone> Zones
        {
            get => _zones;
            set
            {
                if (_zones != value)
                {
                    _zones = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<LocationArea> Areas
        {
            get => _areas;
            set
            {
                if (_areas != value)
                {
                    _areas = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<LocationLevel> Levels
        {
            get => _levels;
            set
            {
                if (_levels != value)
                {
                    _levels = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<LocationContainer> Containers
        {
            get => _containers;
            set
            {
                if (_containers != value)
                {
                    _containers = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<LocationModel> Locations
        {
            get => _locations;
            set
            {
                if (_locations != value)
                {
                    _locations = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
