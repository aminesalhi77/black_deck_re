namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionBasePlayerInfo : PoolElement
{
	[CompilerGenerated]
	private struct <SelectDeck>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarBastionBasePlayerInfo <>4__this; //Field offset: 0x18
		public bool isRemove; //Field offset: 0x20
		public GuildWarPosition warPosition; //Field offset: 0x24
		public int deckIndex; //Field offset: 0x28
		public int slot; //Field offset: 0x2C
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action<Boolean> OnSetShowPreloader; //Field offset: 0x0
	[SerializeField]
	[Space]
	protected GuildWarBastionUserState bastionUserState; //Field offset: 0x50
	[SerializeField]
	[Space]
	protected GameObject userState; //Field offset: 0x58
	[SerializeField]
	protected GameObject emptyState; //Field offset: 0x60
	protected IFeatureGuildWar FeatureGuildWar; //Field offset: 0x68
	protected IFeatureGuilds FeatureGuilds; //Field offset: 0x70
	protected IFeatureDecks FeatureDecks; //Field offset: 0x78
	protected IFeatureGodsDecks FeatureGodsDecks; //Field offset: 0x80
	protected IFeatureCardCollection FeatureCardCollection; //Field offset: 0x88
	protected readonly string BastionPopUpsLocKey; //Field offset: 0x90
	protected readonly string BastionInfoLocKey; //Field offset: 0x98
	protected readonly string GreenColorHex; //Field offset: 0xA0
	protected string LossColorHex; //Field offset: 0xA8
	protected string WinColorHex; //Field offset: 0xB0
	protected Action ButtonAction; //Field offset: 0xB8
	protected NetworkGuildWarChampion Champion; //Field offset: 0xC0
	protected int DeckIndex; //Field offset: 0xC8
	protected IConfigGuildWarMapLocation LocationConfig; //Field offset: 0xD0
	protected bool IsGodSlot; //Field offset: 0xD8

	public static event Action<Boolean> OnSetShowPreloader
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public GuildWarBastionBasePlayerInfo() { }

	[CompilerGenerated]
	public static void add_OnSetShowPreloader(Action<Boolean> value) { }

	public virtual void OnCreate() { }

	public void Prepare(IConfigGuildWarMapLocation locationConfig) { }

	[CompilerGenerated]
	public static void remove_OnSetShowPreloader(Action<Boolean> value) { }

	public virtual void ResetElement() { }

	[AsyncStateMachine(typeof(<SelectDeck>d__24))]
	protected UniTask SelectDeck(GuildWarPosition warPosition, int slot, int deckIndex, bool isRemove, CancellationToken token) { }

}

