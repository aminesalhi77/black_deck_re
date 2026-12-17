namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialMissionItem : TutorialItem
{
	[SerializeField]
	[Space]
	private MissionPanel mission; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 348
	}

	public TutorialMissionItem() { }

	public virtual string get_Id() { }

}

