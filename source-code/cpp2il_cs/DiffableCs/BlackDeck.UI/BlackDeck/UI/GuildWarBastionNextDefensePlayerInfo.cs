namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionNextDefensePlayerInfo : GuildWarBastionBasePlayerInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelCard, Boolean> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__12_0(IDataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public GuildWarBastionNextDefensePlayerInfo <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public DeckBuilderWindow deckBuilderWindow; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal bool <ApplyDeckAsync>b__0() { }

	}

	[CompilerGenerated]
	private struct <ApplyDeckAsync>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarBastionNextDefensePlayerInfo <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass19_0 <>8__1; //Field offset: 0x28
		private DeckType <deckType>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private GameObject highlightState; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private GameObject removeButtonState; //Field offset: 0xE8
	[SerializeField]
	private GameObject applyButtonState; //Field offset: 0xF0
	[SerializeField]
	private GameObject readyState; //Field offset: 0xF8
	[SerializeField]
	[Space]
	private HorizontalLayoutGroup deckLayout; //Field offset: 0x100
	[SerializeField]
	private RectTransform deckContent; //Field offset: 0x108
	private readonly List<GuildWarBastionBaseCard> _deckCards; //Field offset: 0x110
	private GuildWarPosition _warPosition; //Field offset: 0x118
	private int _slot; //Field offset: 0x11C
	private bool _isVisible; //Field offset: 0x120
	private readonly int _cardLayoutSpacing; //Field offset: 0x124
	private readonly int _godsLayoutSpacing; //Field offset: 0x128

	public GuildWarBastionNextDefensePlayerInfo() { }

	private void AddCardToDeck(NetworkUserInfo userInfo, IDataModelCard cardModel, string poolTag) { }

	[AsyncStateMachine(typeof(<ApplyDeckAsync>d__19))]
	private UniTask ApplyDeckAsync(CancellationToken token) { }

	private void NotChampionButtonAction() { }

	public void OnApplyDeckButtonTap() { }

	public void OnRemoveDeckButtonTap() { }

	private void OpenChampionInfoButtonAction() { }

	public void OpenPlayerInfoOnClick() { }

	public virtual void ResetElement() { }

	public void Setup(GuildWarPosition warPosition, int slot, NetworkGuildWarChampion playerChampion, IGuildWarBastionInfo bastionInfo) { }

}

