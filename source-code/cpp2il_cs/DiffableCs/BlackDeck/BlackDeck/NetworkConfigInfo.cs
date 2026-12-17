namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkConfigInfo
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <ConfigId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <VersionMin>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private String[] <Tags>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Url>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Hash>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <CreateTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <ActiveTime>k__BackingField; //Field offset: 0x48

	[JsonProperty("active_time")]
	public private string ActiveTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("config_id")]
	public private string ConfigId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("create_time")]
	public private string CreateTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("hash")]
	public private string Hash
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("id")]
	public private string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("tags")]
	public private String[] Tags
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("url")]
	public private string Url
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("version_min")]
	public private string VersionMin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkConfigInfo() { }

	[CompilerGenerated]
	public string get_ActiveTime() { }

	[CompilerGenerated]
	public string get_ConfigId() { }

	[CompilerGenerated]
	public string get_CreateTime() { }

	[CompilerGenerated]
	public string get_Hash() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public String[] get_Tags() { }

	[CompilerGenerated]
	public string get_Url() { }

	[CompilerGenerated]
	public string get_VersionMin() { }

	[CompilerGenerated]
	private void set_ActiveTime(string value) { }

	[CompilerGenerated]
	private void set_ConfigId(string value) { }

	[CompilerGenerated]
	private void set_CreateTime(string value) { }

	[CompilerGenerated]
	private void set_Hash(string value) { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	[CompilerGenerated]
	private void set_Tags(String[] value) { }

	[CompilerGenerated]
	private void set_Url(string value) { }

	[CompilerGenerated]
	private void set_VersionMin(string value) { }

	public virtual string ToString() { }

}

