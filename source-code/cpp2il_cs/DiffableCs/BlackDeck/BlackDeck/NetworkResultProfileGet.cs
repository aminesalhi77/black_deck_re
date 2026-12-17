namespace BlackDeck;

[Nullable(0)]
[NullableContext(2)]
public class NetworkResultProfileGet : NetworkBackendResult
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<String> <UniqueIds>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private NetworkPlayerSettings <Settings>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private JValue <MailConfig>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> <Data>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private NetworkGuildData <GuildData>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<NetworkPlayerDeck> <decks>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <isBetaAvailable>k__BackingField; //Field offset: 0x78

	[JsonProperty("Data")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Dictionary<String, String> Data
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("decks")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IReadOnlyList<NetworkPlayerDeck> decks
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("GuildData")]
	public NetworkGuildData GuildData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("is_beta_available")]
	public bool isBetaAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("MailConfig")]
	public JValue MailConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("Settings")]
	public NetworkPlayerSettings Settings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("UniqueIds")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<String> UniqueIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetworkResultProfileGet() { }

	[CompilerGenerated]
	public Dictionary<String, String> get_Data() { }

	[CompilerGenerated]
	public IReadOnlyList<NetworkPlayerDeck> get_decks() { }

	[CompilerGenerated]
	public NetworkGuildData get_GuildData() { }

	[CompilerGenerated]
	public bool get_isBetaAvailable() { }

	[CompilerGenerated]
	public JValue get_MailConfig() { }

	[CompilerGenerated]
	public NetworkPlayerSettings get_Settings() { }

	[CompilerGenerated]
	public List<String> get_UniqueIds() { }

	[CompilerGenerated]
	public void set_Data(Dictionary<String, String> value) { }

	[CompilerGenerated]
	public void set_decks(IReadOnlyList<NetworkPlayerDeck> value) { }

	[CompilerGenerated]
	public void set_GuildData(NetworkGuildData value) { }

	[CompilerGenerated]
	public void set_isBetaAvailable(bool value) { }

	[CompilerGenerated]
	public void set_MailConfig(JValue value) { }

	[CompilerGenerated]
	public void set_Settings(NetworkPlayerSettings value) { }

	[CompilerGenerated]
	public void set_UniqueIds(List<String> value) { }

}

