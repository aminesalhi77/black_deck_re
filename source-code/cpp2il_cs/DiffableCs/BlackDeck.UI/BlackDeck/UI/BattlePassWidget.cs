namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattlePassWidget : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public BattlePassWindowData data; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		[NullableContext(2)]
		internal IBaseWindow <ShowBattlePassWindow>b__0() { }

	}

	[SerializeField]
	private GameObject state; //Field offset: 0x30
	[SerializeField]
	[Space]
	private GameObject seasonState; //Field offset: 0x38
	[SerializeField]
	private Slider progressBar; //Field offset: 0x40
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x48
	[SerializeField]
	[Space]
	private GameObject tournamentState; //Field offset: 0x50
	[SerializeField]
	private PositionIcon positionIcon; //Field offset: 0x58
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x60
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x68
	private bool _lockedByLevel; //Field offset: 0x70

	public BattlePassWidget() { }

	private void FeatureBattlePassOnExpReceived(IEventBase eventBase) { }

	private void FeatureBattlePassOnExpReceived(string id) { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	public void ShowBattlePassWindow() { }

	public void UpdateState() { }

	private void UpdateTournamentState() { }

}

