namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DungeonFactionsButton : BaseElement
{
	[SerializeField]
	private TimerBarUI timer; //Field offset: 0x30
	[SerializeField]
	private GameObject activeState; //Field offset: 0x38
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x40
	[SerializeField]
	private TMP_Text lockText; //Field offset: 0x48
	private IFeatureDungeons _featureDungeons; //Field offset: 0x50
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x58
	private IFeatureTimer _featureTimer; //Field offset: 0x60
	private IFeatureRank _featureRank; //Field offset: 0x68
	private bool _isLockFeature; //Field offset: 0x70
	private bool _isLockRank; //Field offset: 0x71
	private int _lockRank; //Field offset: 0x74

	public DungeonFactionsButton() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnTimerUpdated>b__15_0(IConfigDungeonChapter c) { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

	public void Setup() { }

}

