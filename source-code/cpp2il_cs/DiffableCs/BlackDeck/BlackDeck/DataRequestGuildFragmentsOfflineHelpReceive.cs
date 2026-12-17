namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildFragmentsOfflineHelpReceive : BaseRequest<DataRequestGuildFragmentsOfflineHelpReceive, DataResultGuildFragmentsOfflineHelpReceive>
{
	public IReadOnlyList<NetworkGuildFragmentsDonationInfo> DonationInfo; //Field offset: 0x48
	public IReadOnlyDictionary<String, Int32> HelpDonation; //Field offset: 0x50
	public string CardId; //Field offset: 0x58

	[JsonConstructor]
	public DataRequestGuildFragmentsOfflineHelpReceive() { }

	public DataRequestGuildFragmentsOfflineHelpReceive(IReadOnlyList<NetworkGuildFragmentsDonationInfo> fragmentsDonationInfo, IReadOnlyDictionary<String, Int32> helpDonation, string cardId) { }

}

