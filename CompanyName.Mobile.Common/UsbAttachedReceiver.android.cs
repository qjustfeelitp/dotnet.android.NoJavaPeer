using Android.Content;

namespace CompanyName.Mobile.Common;

// does not work even with the attribute
//[BroadcastReceiver(Enabled = false, Exported = false)]
public sealed class UsbAttachedReceiver : BroadcastReceiver
{
    //private Action onUsbAttached;

    //public UsbAttachedReceiver(Action onUsbAttached)
    //{
    //    this.onUsbAttached = onUsbAttached;
    //}

    public override void OnReceive(Context? context, Intent? intent)
    {
        // do nothing
    }
}
