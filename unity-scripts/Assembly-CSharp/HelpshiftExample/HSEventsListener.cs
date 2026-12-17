using System.Collections.Generic;
using Helpshift;

namespace HelpshiftExample;

public class HSEventsListener : IHelpshiftEventsListener
{
	public void AuthenticationFailedForUser(HelpshiftAuthenticationFailureReason reason)
	{
	}

	public void HandleHelpshiftEvent(string eventName, Dictionary<string, object> eventData)
	{
	}
}
