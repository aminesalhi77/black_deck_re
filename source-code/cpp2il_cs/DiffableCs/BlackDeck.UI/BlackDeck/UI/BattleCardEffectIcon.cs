namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardEffectIcon : BaseElement
{
	[SerializeField]
	private DownloadImage effectImage; //Field offset: 0x30
	[SerializeField]
	private Image background; //Field offset: 0x38
	[SerializeField]
	private GameObject durationPanel; //Field offset: 0x40
	[SerializeField]
	private TMP_Text durationLabel; //Field offset: 0x48
	[SerializeField]
	private bool isShowDurationPanel; //Field offset: 0x50

	public BattleCardEffectIcon() { }

	public virtual void ResetElement() { }

	public void Setup(IBattleCardEffectUIData data) { }

}

