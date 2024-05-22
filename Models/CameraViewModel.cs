using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TSmart.ViewModels
{
    public class CameraViewModel : INotifyPropertyChanged
    {
        private string _zoneName;
        private ImageSource _capturedImage;

        public string ZoneName
        {
            get => _zoneName;
            set
            {
                _zoneName = value;
                OnPropertyChanged();
            }
        }

        public ImageSource CapturedImage
        {
            get => _capturedImage;
            set
            {
                _capturedImage = value;
                OnPropertyChanged();
            }
        }

        public ICommand CapturePhotoCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public CameraViewModel()
        {
            CapturePhotoCommand = new Command(async () => await CapturePhotoAsync());
        }

        private async Task CapturePhotoAsync()
        {
            try
            {
                // Request permissions
                var status = await Permissions.RequestAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    // Notify user that permission was denied
                    await Application.Current.MainPage.DisplayAlert("Permission Denied", "Unable to access camera.", "OK");
                    return;
                }

                var photo = await MediaPicker.CapturePhotoAsync();
                if (photo == null)
                {
                    System.Diagnostics.Debug.WriteLine("No photo captured.");
                    return;
                }

                var stream = await photo.OpenReadAsync();
                CapturedImage = ImageSource.FromStream(() => stream);
                System.Diagnostics.Debug.WriteLine("Photo captured and set to CapturedImage.");
            }
            catch (FeatureNotSupportedException fnsEx)
            {
                System.Diagnostics.Debug.WriteLine($"Feature not supported: {fnsEx.Message}");
            }
            catch (PermissionException pEx)
            {
                System.Diagnostics.Debug.WriteLine($"Permission exception: {pEx.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
