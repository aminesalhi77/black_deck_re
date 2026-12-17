namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ArtifactAutoUpgradePopUp : BaseWindowWithData<AutoUpgradePopupData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<AutoUpgradeButton, Boolean> <>9__15_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<AutoUpgradeButton, Boolean> <>9__15_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SelectActiveButton>b__15_0(AutoUpgradeButton button) { }

		[NullableContext(0)]
		internal bool <SelectActiveButton>b__15_2(AutoUpgradeButton button) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public EUpgradeOption upgradeOption; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal bool <SelectActiveButton>b__1(AutoUpgradeButton b) { }

	}

	[SerializeField]
	private DefaultButton upgradeButton; //Field offset: 0x120
	[SerializeField]
	private AutoUpgradeButton[] buttons; //Field offset: 0x128
	private IFeatureTutorial _featureTutorial; //Field offset: 0x130
	private IFeatureSettings _featureSettings; //Field offset: 0x138

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ArtifactAutoUpgradePopUp() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void ClickUpgradeHandler() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnDestroy() { }

	protected virtual void OnOpen() { }

	private void SelectActiveButton() { }

	private void SelectLevelHandler(AutoUpgradeButton selectedButton) { }

	private void SubscribeButtons() { }

	private void UnSubscribeButtons() { }

	private void UpdateButtonsState() { }

}

