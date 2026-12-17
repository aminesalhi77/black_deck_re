namespace HelpshiftExample;

public class HSEventsListener : IHelpshiftEventsListener
{

	public HSEventsListener() { }

	public override void AuthenticationFailedForUser(HelpshiftAuthenticationFailureReason reason) { }

	[NullableContext(1)]
	public override void HandleHelpshiftEvent(string eventName, Dictionary<String, Object> eventData) { }

}

