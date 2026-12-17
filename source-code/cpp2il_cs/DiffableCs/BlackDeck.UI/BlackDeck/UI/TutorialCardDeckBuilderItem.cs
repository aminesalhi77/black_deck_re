namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialCardDeckBuilderItem : TutorialItem
{
	[SerializeField]
	[Space]
	private CardUI card; //Field offset: 0xA0
	[CompilerGenerated]
	private string <OverrideId>k__BackingField; //Field offset: 0xA8

	public virtual string Id
	{
		 get { } //Length: 1824
	}

	public string OverrideId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TutorialCardDeckBuilderItem() { }

	public virtual string get_Id() { }

	[CompilerGenerated]
	public string get_OverrideId() { }

	[CompilerGenerated]
	public void set_OverrideId(string value) { }

}

