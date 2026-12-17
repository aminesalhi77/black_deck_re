namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildShopWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigGuildShopSlot, Int32> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OnOpen>b__14_0(IConfigGuildShopSlot c) { }

	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	[Space]
	private GuildIcon guildIcon; //Field offset: 0x128
	[SerializeField]
	[Space]
	private ScrollRect scrollRect; //Field offset: 0x130
	[SerializeField]
	private GuildShopDynamicGrid guildShopDynamicGrid; //Field offset: 0x138
	[SerializeField]
	[Space]
	private TMP_Text resetTimerText; //Field offset: 0x140
	private IFeatureTimer _featureTimer; //Field offset: 0x148
	private IFeatureGuilds _featureGuilds; //Field offset: 0x150
	private readonly List<GuildShopDynamicController> _dynamicGridControllers; //Field offset: 0x158

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildShopWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	private void OnDataEventGuildShopChanged(IEventBase eventBase) { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnGuildTap() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	protected virtual void ResetWindow() { }

	private void UpdateGuildInfo() { }

	private void UpdateShopControllers() { }

}

