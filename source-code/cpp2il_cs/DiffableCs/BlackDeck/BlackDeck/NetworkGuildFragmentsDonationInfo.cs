namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildFragmentsDonationInfo
{
	[JsonProperty("UserId")]
	private string userId; //Field offset: 0x10
	[JsonProperty("UserName")]
	private string userName; //Field offset: 0x18
	[JsonProperty("Count")]
	private int count; //Field offset: 0x20

	[JsonIgnore]
	public int Count
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string UserId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string UserName
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public NetworkGuildFragmentsDonationInfo() { }

	public int get_Count() { }

	public string get_UserId() { }

	public string get_UserName() { }

}

