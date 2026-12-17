namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class Bundle
{
	[JsonProperty("name")]
	public string name; //Field offset: 0x10
	[JsonProperty("size")]
	public int size; //Field offset: 0x18
	[JsonProperty("hash")]
	public string hash; //Field offset: 0x20
	[JsonProperty("abGroup")]
	public int abGroup; //Field offset: 0x28

	public string DistributorName
	{
		 get { } //Length: 132
	}

	public string Key
	{
		 get { } //Length: 500
	}

	public Bundle() { }

	public string get_DistributorName() { }

	public string get_Key() { }

	public Hash128 GetHash() { }

	public virtual string ToString() { }

}

