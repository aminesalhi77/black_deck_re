using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public class NotificationWindowData : WindowData
{
	public ConfigEnums.NotificationWindowType Type;

	public IDataModelMission Mission;

	public string EventId;

	public int EventScore;

	public string FragmentCardId;

	public string DonationUserName;

	public int FragmentsReceivedCount;

	public IReadOnlyList<IDataModelItem>? Loot { get; }

	public NotificationWindowData(IDataModelMission mission)
	{
	}

	public NotificationWindowData(string eventId, int eventScore, IReadOnlyList<IDataModelItem>? loot)
	{
	}

	public NotificationWindowData(string cardId, string donationUserName, int fragmentsReceivedCount)
	{
	}
}
