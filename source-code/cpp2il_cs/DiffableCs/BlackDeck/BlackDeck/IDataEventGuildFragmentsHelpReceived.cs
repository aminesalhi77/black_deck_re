namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventGuildFragmentsHelpReceived : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<UserFragmentsDonationInfo> DonationHistory
	{
		 get { } //Length: 0
	}

	public bool IsRealTimeDonation
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public IReadOnlyList<UserFragmentsDonationInfo> get_DonationHistory() { }

	public bool get_IsRealTimeDonation() { }

}

