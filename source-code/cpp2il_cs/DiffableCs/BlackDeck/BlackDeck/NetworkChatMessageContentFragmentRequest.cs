namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentFragmentRequest
{
	[JsonProperty("current")]
	private int current; //Field offset: 0x10
	[JsonProperty("max")]
	private int max; //Field offset: 0x14
	[JsonProperty("card_id")]
	private string cardId; //Field offset: 0x18
	[JsonProperty("donation_history")]
	private List<UserFragmentsDonationInfo> donationHistory; //Field offset: 0x20

	[JsonIgnore]
	public string CardId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Current
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public List<UserFragmentsDonationInfo> DonationHistory
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Max
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentFragmentRequest() { }

	public string get_CardId() { }

	public int get_Current() { }

	public List<UserFragmentsDonationInfo> get_DonationHistory() { }

	public int get_Max() { }

}

