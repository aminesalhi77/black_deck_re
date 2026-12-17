namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeaturePlayer : DataFeatureBase
{
	private int _lastRank; //Field offset: 0x20
	private NetworkPlayerSettings _settings; //Field offset: 0x28
	[CompilerGenerated]
	private List<String> <UniqueIds>k__BackingField; //Field offset: 0x30

	public bool IsArenaBan
	{
		 get { } //Length: 132
	}

	public bool IsGuildsBan
	{
		 get { } //Length: 132
	}

	public bool IsLiveopsBan
	{
		 get { } //Length: 132
	}

	public int LastRank
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public List<String> UniqueIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataFeaturePlayer() { }

	public bool get_IsArenaBan() { }

	public bool get_IsGuildsBan() { }

	public bool get_IsLiveopsBan() { }

	public int get_LastRank() { }

	[CompilerGenerated]
	public List<String> get_UniqueIds() { }

	public string GetUniqueId(bool temp) { }

	public void set_LastRank(int value) { }

	[CompilerGenerated]
	public void set_UniqueIds(List<String> value) { }

	public void SetSettings(NetworkPlayerSettings data, out DataEventPlayerBanStatusChanged banStatusChangedEvent) { }

}

