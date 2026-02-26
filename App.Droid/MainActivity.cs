using _Microsoft.Android.Resource.Designer;
using Abcdefg.Music;
using CompanyName.Mobile.Common;

namespace App.Droid
{
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    public class MainActivity : Activity
    {
        private UsbAttachedReceiver? usbAttachedReceiver;
        private AnotherBroadcastReceiver? anotherBroadcastReceiver;

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Set our view from the "main" layout resource
            SetContentView(ResourceConstant.Layout.activity_main);

            // just use some type that derives from java type
            this.anotherBroadcastReceiver ??= new AnotherBroadcastReceiver(() => { });
            this.usbAttachedReceiver ??= new UsbAttachedReceiver(() => { });
        }
    }
}