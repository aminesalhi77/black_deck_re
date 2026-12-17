namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarChampionsPopUpDynamicController
{
	[CompilerGenerated]
	private NetworkGuildWarChampion <Champion>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsPlanningState>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsSelectable>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private bool <IsSelectDisabled>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	private readonly Action<NetworkGuildWarChampion> <OnSelected>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Action<NetworkGuildWarChampion> <OnDeselected>k__BackingField; //Field offset: 0x28

	public private NetworkGuildWarChampion Champion
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private bool IsPlanningState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private bool IsSelectable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private bool IsSelectDisabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public Action<NetworkGuildWarChampion> OnDeselected
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Action<NetworkGuildWarChampion> OnSelected
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarChampionsPopUpDynamicController(NetworkGuildWarChampion champion, bool isPlanningState, bool isSelectable, bool isSelectDisabled, Action<NetworkGuildWarChampion> onSelected, Action<NetworkGuildWarChampion> onDeselected) { }

	[CompilerGenerated]
	public NetworkGuildWarChampion get_Champion() { }

	[CompilerGenerated]
	public bool get_IsPlanningState() { }

	[CompilerGenerated]
	public bool get_IsSelectable() { }

	[CompilerGenerated]
	public bool get_IsSelectDisabled() { }

	[CompilerGenerated]
	public Action<NetworkGuildWarChampion> get_OnDeselected() { }

	[CompilerGenerated]
	public Action<NetworkGuildWarChampion> get_OnSelected() { }

	[CompilerGenerated]
	private void set_Champion(NetworkGuildWarChampion value) { }

	[CompilerGenerated]
	private void set_IsPlanningState(bool value) { }

	[CompilerGenerated]
	private void set_IsSelectable(bool value) { }

	[CompilerGenerated]
	private void set_IsSelectDisabled(bool value) { }

	public void UpdateController(NetworkGuildWarChampion champion, bool isPlanningState, bool isSelectable, bool isSelectDisabled) { }

}

