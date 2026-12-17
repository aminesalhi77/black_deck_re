namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TownHallStatPanel : BaseElement
{
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text valueText; //Field offset: 0x38

	public TownHallStatPanel() { }

	public virtual void ResetElement() { }

	public void Setup(int level) { }

}

