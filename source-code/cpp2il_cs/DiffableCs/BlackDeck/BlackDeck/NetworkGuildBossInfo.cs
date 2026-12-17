namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildBossInfo
{
	[JsonProperty("Type")]
	private int type; //Field offset: 0x10
	[JsonProperty("Revision")]
	private int revision; //Field offset: 0x14
	[JsonProperty("OpenDifficulty")]
	private int openDifficulty; //Field offset: 0x18
	[JsonProperty("Difficulties")]
	private List<NetworkGuildBossDifficulty> difficulties; //Field offset: 0x20

	[JsonIgnore]
	public List<NetworkGuildBossDifficulty> Difficulties
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public GuildBossDifficulty OpenDifficulty
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public int Revision
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public GuildBossType Type
	{
		 get { } //Length: 8
	}

	public NetworkGuildBossInfo() { }

	public List<NetworkGuildBossDifficulty> get_Difficulties() { }

	public GuildBossDifficulty get_OpenDifficulty() { }

	public int get_Revision() { }

	public GuildBossType get_Type() { }

	public void set_OpenDifficulty(GuildBossDifficulty value) { }

	public void set_Revision(int value) { }

}

