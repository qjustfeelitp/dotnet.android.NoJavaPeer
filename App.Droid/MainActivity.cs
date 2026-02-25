using _Microsoft.Android.Resource.Designer;
using CompanyName.Mobile.Common;

namespace App.Droid
{
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    public class MainActivity : Activity
    {
        private UsbAttachedReceiver? usbAttachedReceiver;

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Set our view from the "main" layout resource
            SetContentView(ResourceConstant.Layout.activity_main);

            this.usbAttachedReceiver ??= new UsbAttachedReceiver();

            // this is how we register for the reproduction not needed
            //ContextCompat.RegisterReceiver(this, this.usbAttachedReceiver, new IntentFilter(UsbManager.ActionUsbDeviceAttached), ContextCompat.ReceiverNotExported);
        }
    }
}