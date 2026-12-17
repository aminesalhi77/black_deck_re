namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildFragmentsHelpReceive : BaseRequest<DataRequestGuildFragmentsHelpReceive, DataResultGuildFragmentsHelpReceive>
{
	public IReadOnlyList<UserFragmentsDonationInfo> DonationHistory; //Field offset: 0x48
	public string CardId; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildFragmentsHelpReceive() { }

	public DataRequestGuildFragmentsHelpReceive(IReadOnlyList<UserFragmentsDonationInfo> donationHistory, string cardId) { }

}

