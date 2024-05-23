using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Util;
using Android.Widget;
using CommunityToolkit.Mvvm.Messaging;
using TSmart.Models;
using TSmart.Views;
using Microsoft.Maui.Controls;
using AndroidX.Fragment.App;
using Google.AR.Core;
using Google.AR.Core.Exceptions;
using Android.Opengl;
using Android.Views;
using Javax.Microedition.Khronos.Opengles;

namespace TSmart
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Register the broadcast receiver
            IntentFilter filter = new();
            filter.AddAction("com.bymeow.tsmart.ACTION");
            filter.AddCategory("android.intent.category.DEFAULT");

            RegisterReceiver(new DataWedgeReceiver(), filter);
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
                        WeakReferenceMessenger.Default.Send<OpenInventoryMenuMessage>(new OpenInventoryMenuMessage()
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

        //public override void OnBackPressed()
        //{
        //    Toast.MakeText(this, "Back button pressed!", ToastLength.Short).Show();
        //}
    }
}
