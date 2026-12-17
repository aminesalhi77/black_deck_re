namespace Helpshift;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftAndroidEventsListener : AndroidJavaProxy
{
	private IHelpshiftEventsListener externalHelpshiftEventsListener; //Field offset: 0x20

	public HelpshiftAndroidEventsListener(IHelpshiftEventsListener externalEventsListener) { }

	private void onEventOccurred(string eventName, string eventDataJson) { }

	private void onUserAuthenticationFailure(int reason) { }

}

