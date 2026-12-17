namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class UnlockDungeonWindow : BaseWindowWithData<UnlockDungeonWindowData>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public string dungeonId; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(IConfigDungeonChapter c) { }

	}

	private const string Localization = "PopUps.UnlockDungeon."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text confirmText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text waitOrBuyText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text timerText; //Field offset: 0x140
	[SerializeField]
	private DownloadImage dungeonImage; //Field offset: 0x148
	[SerializeField]
	private TMP_Text unlockButtonText; //Field offset: 0x150
	private UniTask _unlockDungeon; //Field offset: 0x158
	private string dungeonId; //Field offset: 0x168
	private IFeatureTimer _featureTimer; //Field offset: 0x170
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public UnlockDungeonWindow() { }

	[CompilerGenerated]
	private void <OnUnlockButtonClick>b__22_0(PurchaseRequestBase r) { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private bool CheckPrice(int priceGems) { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void OnUnlockButtonClick() { }

	protected virtual void ResetWindow() { }

	private void Setup(string dungeonId) { }

	private void UpdateTimer() { }

	private void UpdateUnlockButton() { }

}

