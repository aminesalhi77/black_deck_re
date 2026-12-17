using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataEventGuildFragmentsHelpReceived : IDataEventGuildFragmentsHelpReceived, IDataEventBase, IEventBase
{
	public IReadOnlyList<UserFragmentsDonationInfo> DonationHistory { get; }

	public string CardId { get; }

	public bool IsRealTimeDonation { get; }

	public DataEventGuildFragmentsHelpReceived(bool isRealTimeDonation, List<UserFragmentsDonationInfo> donationHistory, string cardId)
	{
	}
}
