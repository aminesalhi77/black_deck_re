namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class UserFragmentsDonationInfo
{
	[JsonProperty("user_id")]
	private string userId; //Field offset: 0x10
	[JsonProperty("count")]
	private int count; //Field offset: 0x18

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

	[JsonConstructor]
	public UserFragmentsDonationInfo() { }

	public UserFragmentsDonationInfo(string userId, int count) { }

	public int get_Count() { }

	public string get_UserId() { }

}

