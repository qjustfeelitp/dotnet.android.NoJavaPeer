using Android.Content;

namespace Abcdefg.Music;

public sealed class AnotherBroadcastReceiver : BroadcastReceiver
{
    private Action onSomethingHappened;

    public AnotherBroadcastReceiver(Action onSomethingHappened)
    {
        this.onSomethingHappened = onSomethingHappened;
    }

    /// <inheritdoc />
    public override void OnReceive(Context? context, Intent? intent)
    {
        // Do nothing
    }
}
