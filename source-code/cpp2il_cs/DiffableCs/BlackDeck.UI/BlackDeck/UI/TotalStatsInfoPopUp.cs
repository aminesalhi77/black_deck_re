namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TotalStatsInfoPopUp : BaseWindow
{
	[CompilerGenerated]
	private struct <CheckScroll>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public EffectScroll scroll; //Field offset: 0x20
		[Nullable(0)]
		public TotalStatsInfoPopUp <>4__this; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TabsPanel tabsPanel; //Field offset: 0x118
	[SerializeField]
	[Space]
	private RectTransform contentPanelRect; //Field offset: 0x120
	[SerializeField]
	private EffectScroll statsPanelScroll; //Field offset: 0x128
	[SerializeField]
	private EffectScroll infoPanelScroll; //Field offset: 0x130
	[SerializeField]
	[Space]
	private TotalStatPanel titlePanel; //Field offset: 0x138
	[SerializeField]
	private TotalStatPanel baseStatPanel; //Field offset: 0x140
	[SerializeField]
	private TotalStatPanel artifactsStatPanel; //Field offset: 0x148
	[SerializeField]
	private TotalStatPanel townHallStatPanel; //Field offset: 0x150
	[SerializeField]
	private TotalStatPanel foilStatPanel; //Field offset: 0x158
	[SerializeField]
	private TotalStatPanel arenaStatPanel; //Field offset: 0x160
	[SerializeField]
	private TotalStatPanel traitsStatPanel; //Field offset: 0x168
	[SerializeField]
	private TotalStatPanel skinsStatPanel; //Field offset: 0x170
	[SerializeField]
	private TotalStatPanel totalStatPanel; //Field offset: 0x178
	[SerializeField]
	[Space]
	private Image lineImage; //Field offset: 0x180
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x188
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0x190
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x198
	private IDeckCard _deckCard; //Field offset: 0x1A0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TotalStatsInfoPopUp() { }

	[AsyncStateMachine(typeof(<CheckScroll>d__26))]
	private UniTask CheckScroll(EffectScroll scroll, CancellationToken token) { }

	public virtual WindowType get_WindowType() { }

	private void OnCardDestroyed(string id) { }

	public virtual void OnCreate() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	private void ResetScroll(EffectScroll scroll) { }

	protected virtual void ResetWindow() { }

	public void Setup(IDeckCard deckCard) { }

	private void SetupSkins() { }

	private void SetupTraits() { }

}

