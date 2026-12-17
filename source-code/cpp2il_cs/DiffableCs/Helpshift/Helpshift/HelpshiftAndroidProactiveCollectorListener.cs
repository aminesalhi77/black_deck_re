namespace Helpshift;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftAndroidProactiveCollectorListener : AndroidJavaProxy
{
	private IHelpshiftProactiveAPIConfigCollector externalHelpshiftEventsListener; //Field offset: 0x20

	public HelpshiftAndroidProactiveCollectorListener(IHelpshiftProactiveAPIConfigCollector externalEventsListener) { }

	private string getApiConfigString() { }

}

