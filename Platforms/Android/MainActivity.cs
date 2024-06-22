using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Util;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using CommunityToolkit.Mvvm.Messaging;
using TSmart.Models;


namespace TSmart
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        const int RequestCameraId = 0;
        readonly string[] PermissionsCamera =
        {
            Android.Manifest.Permission.Camera
        };

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Window.SetSoftInputMode(Android.Views.SoftInput.AdjustPan);

            // Register the broadcast receiver
            IntentFilter filter = new();
            filter.AddAction("com.bymeow.tsmart.ACTION");
            filter.AddCategory("android.intent.category.DEFAULT");

            RegisterReceiver(new DataWedgeReceiver(), filter);

            if (ContextCompat.CheckSelfPermission(this, Android.Manifest.Permission.Camera) != (int)Permission.Granted)
            {
                ActivityCompat.RequestPermissions(this, PermissionsCamera, RequestCameraId);
            }
        }

        [BroadcastReceiver(Enabled = true)]
        public class DataWedgeReceiver : BroadcastReceiver
        {
            public override void OnReceive(Context context, Intent intent)
            {
                try
                {
                    if ("com.bymeow.tsmart.ACTION" == intent.Action)
                    {
                        string? scannedData = intent.GetStringExtra("com.symbol.datawedge.data_string");
                        Log.Info("DataWedgeScan", $"Scanned Data: {scannedData}");
                        WeakReferenceMessenger.Default.Send(new OpenInventoryMenuMessage()
                        {
                            Result = scannedData

                        });
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("DataWedgeReceiver", "Error in OnReceive: " + ex.Message);
                }
            }
        }
    }
}
