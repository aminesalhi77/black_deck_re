namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleRedealCardsUI : BaseElement
{
	[SerializeField]
	private RectTransform buttonRect; //Field offset: 0x30
	[SerializeField]
	private GameObject adRewardLabel; //Field offset: 0x38
	[SerializeField]
	private GameObject adSkipTicketLabel; //Field offset: 0x40
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x48
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x50
	private IFeatureBattle _featureBattle; //Field offset: 0x58
	private IFeatureApplication _featureApplication; //Field offset: 0x60
	private IFeatureAutoGrinding _featureAutoGrinding; //Field offset: 0x68

	public BattleRedealCardsUI() { }

	[CompilerGenerated]
	private void <Hide>b__12_0() { }

	[CompilerGenerated]
	private void <OnAdRewardShowed>b__10_0() { }

	public void Hide() { }

	private void OnAdRewardShowed() { }

	public void OnButtonClick() { }

	public void OnOpen() { }

	public virtual void ResetElement() { }

}

