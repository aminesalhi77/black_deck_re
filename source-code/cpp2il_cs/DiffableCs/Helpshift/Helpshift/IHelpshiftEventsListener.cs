namespace Helpshift;

[NullableContext(1)]
public interface IHelpshiftEventsListener
{

	public void AuthenticationFailedForUser(HelpshiftAuthenticationFailureReason reason) { }

	public void HandleHelpshiftEvent(string eventName, Dictionary<String, Object> eventData) { }

}

