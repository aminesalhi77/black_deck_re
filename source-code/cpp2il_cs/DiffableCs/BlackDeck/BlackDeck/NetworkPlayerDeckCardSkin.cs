namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkPlayerDeckCardSkin
{
	[JsonProperty("skinId")]
	private string skinId; //Field offset: 0x10
	[JsonProperty("level")]
	private int level; //Field offset: 0x18
	[JsonProperty("isSelected")]
	private bool isSelected; //Field offset: 0x1C

	[JsonIgnore]
	public bool IsSelected
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Level
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string SkinId
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public NetworkPlayerDeckCardSkin() { }

	public NetworkPlayerDeckCardSkin(string skinId, int level, bool isSelected) { }

	public bool get_IsSelected() { }

	public int get_Level() { }

	public string get_SkinId() { }

}

