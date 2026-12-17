using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildFragmentsOfflineHelpReceive : BaseRequest<DataRequestGuildFragmentsOfflineHelpReceive, DataResultGuildFragmentsOfflineHelpReceive>
{
	public IReadOnlyList<NetworkGuildFragmentsDonationInfo> DonationInfo;

	public IReadOnlyDictionary<string, int> HelpDonation;

	public string CardId;

	[JsonConstructor]
	public DataRequestGuildFragmentsOfflineHelpReceive()
	{
	}

	public DataRequestGuildFragmentsOfflineHelpReceive(IReadOnlyList<NetworkGuildFragmentsDonationInfo> fragmentsDonationInfo, IReadOnlyDictionary<string, int> helpDonation, string cardId)
	{
	}
}
