namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentGuildEdit
{
	[JsonProperty("old_description")]
	private string oldDescription; //Field offset: 0x10
	[JsonProperty("new_description")]
	private string newDescription; //Field offset: 0x18
	[JsonProperty("old_icon")]
	private string oldIcon; //Field offset: 0x20
	[JsonProperty("new_icon")]
	private string newIcon; //Field offset: 0x28
	[JsonProperty("old_open")]
	private bool oldOpen; //Field offset: 0x30
	[JsonProperty("new_open")]
	private bool newOpen; //Field offset: 0x31
	[JsonProperty("old_min_rank")]
	private int oldMinRank; //Field offset: 0x34
	[JsonProperty("new_min_rank")]
	private int newMinRank; //Field offset: 0x38
	[JsonProperty("old_lang_tag")]
	private string oldLangTag; //Field offset: 0x40
	[JsonProperty("new_lang_tag")]
	private string newLangTag; //Field offset: 0x48
	[JsonProperty("old_name")]
	private string oldName; //Field offset: 0x50
	[JsonProperty("new_name")]
	private string newName; //Field offset: 0x58

	[JsonIgnore]
	public string NewDescription
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string NewIcon
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string NewLangTag
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int NewMinRank
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string NewName
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool NewOpen
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string OldDescription
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string OldIcon
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string OldLangTag
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int OldMinRank
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string OldName
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool OldOpen
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentGuildEdit() { }

	public string get_NewDescription() { }

	public string get_NewIcon() { }

	public string get_NewLangTag() { }

	public int get_NewMinRank() { }

	public string get_NewName() { }

	public bool get_NewOpen() { }

	public string get_OldDescription() { }

	public string get_OldIcon() { }

	public string get_OldLangTag() { }

	public int get_OldMinRank() { }

	public string get_OldName() { }

	public bool get_OldOpen() { }

}

