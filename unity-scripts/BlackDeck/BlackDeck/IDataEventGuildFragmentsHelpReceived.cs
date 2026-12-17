using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventGuildFragmentsHelpReceived : IDataEventBase, IEventBase
{
	IReadOnlyList<UserFragmentsDonationInfo> DonationHistory { get; }

	string CardId { get; }

	bool IsRealTimeDonation { get; }
}
