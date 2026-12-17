namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArenaPlayerInfoUpdater
{
	[CompilerGenerated]
	private IDataModelArenaPlayer <ArenaPlayer>k__BackingField; //Field offset: 0x10
	private IFeatureGuilds _featureGuilds; //Field offset: 0x18
	private Action _onUpdate; //Field offset: 0x20
	private bool _isUpdated; //Field offset: 0x28

	public private IDataModelArenaPlayer ArenaPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ArenaPlayerInfoUpdater() { }

	public void Create() { }

	[CompilerGenerated]
	public IDataModelArenaPlayer get_ArenaPlayer() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_ArenaPlayer(IDataModelArenaPlayer value) { }

	public void Setup(IDataModelArenaPlayer arenaPlayer, Action onUpdate, bool isUpdated = true) { }

	private void UpdateArenaPlayer(IDataModelArenaPlayer arenaPlayer) { }

}

