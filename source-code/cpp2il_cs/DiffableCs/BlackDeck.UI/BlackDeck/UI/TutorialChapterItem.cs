namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialChapterItem : TutorialItem
{
	[SerializeField]
	private MapDotStageUI stageUI; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 132
	}

	public TutorialChapterItem() { }

	public virtual string get_Id() { }

}

