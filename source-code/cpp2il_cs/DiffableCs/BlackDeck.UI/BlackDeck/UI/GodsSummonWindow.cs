namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsSummonWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public DateTime currentTime; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		[NullableContext(0)]
		internal bool <SetupAltars>b__0(IConfigCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public DateTime currentTime; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <SetupGods>b__0(IConfigCard c) { }

	}

	[Header("Controller")]
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	private RectTransform altarsRoot; //Field offset: 0x128
	[SerializeField]
	private SummonSnapScroll summonSnapScroll; //Field offset: 0x130
	[SerializeField]
	private GodsSummonButtonsPanel summonButtonsPanel; //Field offset: 0x138
	[SerializeField]
	private RectTransform previewInfoButton; //Field offset: 0x140
	private readonly List<GodsSummonCardUI> _altarCards; //Field offset: 0x148
	private IFeatureTutorial _featureTutorial; //Field offset: 0x150
	private IFeatureTimer _featureTimer; //Field offset: 0x158

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GodsSummonWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	public void OnFindTapHandler() { }

	public void OnInfoTapHandler() { }

	protected virtual void OnOpen() { }

	public void OnPreviewInfoTapHandler() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void SetupAltars() { }

	private void SetupGods() { }

	private void TriggerOpen() { }

}

