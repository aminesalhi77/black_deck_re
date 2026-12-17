namespace BlackDeck;

[Nullable(0)]
[NullableContext(2)]
public sealed class NetworkResultABGroup
{
	[JsonIgnore]
	private Version _versionData; //Field offset: 0x10
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <UserId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <DeviceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Version>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <ABGroup>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private long <CreatedAt>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private long <UpdatedAt>k__BackingField; //Field offset: 0x48

	[JsonProperty("ab_group")]
	public int ABGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("created_at")]
	public long CreatedAt
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("device_id")]
	public string DeviceId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("id")]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("updated_at")]
	public long UpdatedAt
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("user_id")]
	public string UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("version")]
	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(1)]
	public Version VersionData
	{
		[NullableContext(1)]
		 get { } //Length: 232
	}

	public NetworkResultABGroup() { }

	[CompilerGenerated]
	public int get_ABGroup() { }

	[CompilerGenerated]
	public long get_CreatedAt() { }

	[CompilerGenerated]
	public string get_DeviceId() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public long get_UpdatedAt() { }

	[CompilerGenerated]
	public string get_UserId() { }

	[CompilerGenerated]
	public string get_Version() { }

	[NullableContext(1)]
	public Version get_VersionData() { }

	[CompilerGenerated]
	public void set_ABGroup(int value) { }

	[CompilerGenerated]
	public void set_CreatedAt(long value) { }

	[CompilerGenerated]
	public void set_DeviceId(string value) { }

	[CompilerGenerated]
	public void set_Id(string value) { }

	[CompilerGenerated]
	public void set_UpdatedAt(long value) { }

	[CompilerGenerated]
	public void set_UserId(string value) { }

	[CompilerGenerated]
	public void set_Version(string value) { }

}

