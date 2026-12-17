namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardEffectButtonPanel : BaseElement
{
	[SerializeField]
	private TMP_Text buttonLabel; //Field offset: 0x30
	[SerializeField]
	private TMP_Text buttonAdditionalLabel; //Field offset: 0x38
	[SerializeField]
	private GameObject buttonBackIcon; //Field offset: 0x40
	[SerializeField]
	private GameObject buttonEffectsBar; //Field offset: 0x48
	[SerializeField]
	private BattleCardEffectIcon[] buttonIconBar; //Field offset: 0x50

	public BattleCardEffectButtonPanel() { }

	public virtual void ResetElement() { }

	public void SetState(bool isEffectInfo) { }

	public void Setup(IEnumerable<IBattleCardEffectUIData> data) { }

}

