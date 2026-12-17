namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardLevelParamPanel : BaseElement
{
	[SerializeField]
	private UpgradeParamEffect paramEffect; //Field offset: 0x30
	[SerializeField]
	private UpgradeParamPanel paramPanel; //Field offset: 0x38

	public CardLevelParamPanel() { }

	public void PlayAnimation() { }

	public virtual void ResetElement() { }

	public void SetupParamPanel(string currentStat, string nextStat) { }

}

