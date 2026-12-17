namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialSkillSlot : TutorialItem
{
	[SerializeField]
	[Space]
	protected SkillSlot skillSlot; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 136
	}

	public TutorialSkillSlot() { }

	public virtual string get_Id() { }

}

