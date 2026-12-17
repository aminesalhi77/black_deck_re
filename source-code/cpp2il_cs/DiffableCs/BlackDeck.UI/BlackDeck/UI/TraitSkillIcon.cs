namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TraitSkillIcon : BaseElement
{
	[SerializeField]
	private DownloadImage traitImage; //Field offset: 0x30
	[SerializeField]
	private TMP_Text traitText; //Field offset: 0x38

	public TraitSkillIcon() { }

	public virtual void ResetElement() { }

	public void Setup(string spriteName, int traitLevel) { }

}

