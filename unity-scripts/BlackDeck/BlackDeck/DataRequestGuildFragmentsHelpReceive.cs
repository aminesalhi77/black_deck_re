using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildFragmentsHelpReceive : BaseRequest<DataRequestGuildFragmentsHelpReceive, DataResultGuildFragmentsHelpReceive>
{
	public IReadOnlyList<UserFragmentsDonationInfo> DonationHistory;

	public string CardId;

	[JsonConstructor]
	public DataRequestGuildFragmentsHelpReceive()
	{
	}

	public DataRequestGuildFragmentsHelpReceive(IReadOnlyList<UserFragmentsDonationInfo> donationHistory, string cardId)
	{
	}
}
