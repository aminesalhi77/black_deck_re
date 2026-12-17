namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsPreBattleWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DecksPreBattlePanel enemyDecks; //Field offset: 0x120
	[SerializeField]
	private DecksPreBattlePanel myDecks; //Field offset: 0x128
	private IFeatureTutorial _featureTutorial; //Field offset: 0x130
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x138
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x140
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x148

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GodsPreBattleWindow() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnAutoEquipDeckHandler(string changedDeckId) { }

	public void OnBattleTap() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	public void Setup(IReadOnlyList<IDeckCard> cards) { }

}

