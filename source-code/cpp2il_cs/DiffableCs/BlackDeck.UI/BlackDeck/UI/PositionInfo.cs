namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PositionInfo : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public PositionInfo <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigGuildWarMapLocation mapLocation; //Field offset: 0x18
		public int i; //Field offset: 0x20
		[Nullable(0)]
		public Func<NetworkGuildWarChampion, Boolean> <>9__0; //Field offset: 0x28

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_1
	{
		[Nullable(0)]
		public NetworkGuildWarChampion champion; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass23_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass23_1() { }

		[NullableContext(0)]
		internal bool <Setup>b__1(NetworkGuildWarAction a) { }

		[NullableContext(0)]
		internal bool <Setup>b__2(NetworkGuildWarAction a) { }

	}

	[SerializeField]
	private Image lockStateImage; //Field offset: 0x30
	[SerializeField]
	private GameObject attackState; //Field offset: 0x38
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x40
	[SerializeField]
	[Space]
	private Image spotImage; //Field offset: 0x48
	[SerializeField]
	private Image playerDeckAlertImage; //Field offset: 0x50
	[SerializeField]
	private Sprite unitSpotSprite; //Field offset: 0x58
	[SerializeField]
	private Sprite godSpotSprite; //Field offset: 0x60
	[SerializeField]
	private TMP_Text slotsCountText; //Field offset: 0x68
	private string _attackerGuildId; //Field offset: 0x70
	private GuildWarPosition _warPosition; //Field offset: 0x78
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x80
	private IFeatureGuilds _featureGuilds; //Field offset: 0x88
	private IFeatureArena _featureArena; //Field offset: 0x90
	private bool _isDestroyed; //Field offset: 0x98
	private bool _isAnySlotsForAttack; //Field offset: 0x99
	private bool _isAllFilled; //Field offset: 0x9A

	public bool IsAllFilled
	{
		 get { } //Length: 8
	}

	public bool IsAnySlotsForAttack
	{
		 get { } //Length: 8
	}

	public bool IsDestroyed
	{
		 get { } //Length: 8
	}

	public PositionInfo() { }

	private bool CheckChampionPositionSlot(NetworkGuildWarChampion champion, int slot) { }

	public bool get_IsAllFilled() { }

	public bool get_IsAnySlotsForAttack() { }

	public bool get_IsDestroyed() { }

	private bool IsDestroyedSlot(NetworkGuildWarAction action, NetworkGuildWarChampion champion, int slot, IConfigGuildWarMapLocation locationConfig) { }

	private bool IsFightSlot(NetworkGuildWarAction action, NetworkGuildWarChampion champion, int slot) { }

	public virtual void OnCreate() { }

	public void Setup(string attackerGuildId, GuildWarPosition warPosition, IEnumerable<NetworkGuildWarChampion> champions, IEnumerable<NetworkGuildWarAction> actions, bool isLockState) { }

}

