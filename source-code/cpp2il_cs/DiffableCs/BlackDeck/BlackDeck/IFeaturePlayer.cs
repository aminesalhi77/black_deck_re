namespace BlackDeck;

[NullableContext(1)]
public interface IFeaturePlayer : IFeature
{

	public event Action OnPlayerAvatarAdded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<Int32> OnPlayerAvatarChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnPlayerIsBannedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<Int32> OnPlayerRankChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public List<String> ABSegmentsList
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsArenaBan
	{
		 get { } //Length: 0
	}

	public bool IsGuildsBan
	{
		 get { } //Length: 0
	}

	public bool IsLiveopsBan
	{
		 get { } //Length: 0
	}

	public int LastRank
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool NewRankAchieved
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnPlayerAvatarAdded(Action value) { }

	[CompilerGenerated]
	public void add_OnPlayerAvatarChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public void add_OnPlayerIsBannedChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnPlayerRankChanged(Action<Int32> value) { }

	public List<String> get_ABSegmentsList() { }

	public bool get_IsArenaBan() { }

	public bool get_IsGuildsBan() { }

	public bool get_IsLiveopsBan() { }

	public int get_LastRank() { }

	public bool get_NewRankAchieved() { }

	public string GetUniqueId(bool temp) { }

	[CompilerGenerated]
	public void remove_OnPlayerAvatarAdded(Action value) { }

	[CompilerGenerated]
	public void remove_OnPlayerAvatarChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public void remove_OnPlayerIsBannedChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnPlayerRankChanged(Action<Int32> value) { }

	public void set_ABSegmentsList(List<String> value) { }

	public void set_LastRank(int value) { }

	public void set_NewRankAchieved(bool value) { }

	public void SetSettings(NetworkPlayerSettings data) { }

	[NullableContext(0)]
	public UniTask<Boolean> TryCheckProfile(bool ignoreTimer, CancellationToken token) { }

}

