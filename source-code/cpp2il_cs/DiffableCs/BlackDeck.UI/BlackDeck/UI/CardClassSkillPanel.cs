namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardClassSkillPanel : BaseElement
{
	[SerializeField]
	private DownloadImage skillIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text labelText; //Field offset: 0x38

	public CardClassSkillPanel() { }

	public virtual void ResetElement() { }

	public void Setup(string spriteName, string label) { }

}

