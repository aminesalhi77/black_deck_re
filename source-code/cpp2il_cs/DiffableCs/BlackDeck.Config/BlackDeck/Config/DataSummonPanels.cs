namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataSummonPanels : IDataSummonPanel
{
	[SerializeField]
	private string namePanel; //Field offset: 0x10
	[SerializeField]
	[Space]
	private Color backgroundColor; //Field offset: 0x18
	[SerializeField]
	private Color shadowColor; //Field offset: 0x28
	[SerializeField]
	private Color imageShadowColor; //Field offset: 0x38
	[SerializeField]
	[Space]
	private TimerStyleType timerStyleType; //Field offset: 0x48
	[SerializeField]
	[Space]
	private List<DataSummonCard> summonCards; //Field offset: 0x50

	public override Color BackgroundColor
	{
		 get { } //Length: 12
	}

	public override Color ImageShadowColor
	{
		 get { } //Length: 12
	}

	public override string NamePanel
	{
		 get { } //Length: 8
	}

	public override Color ShadowColor
	{
		 get { } //Length: 12
	}

	public override IReadOnlyList<IDataSummonCard> SummonCards
	{
		 get { } //Length: 8
	}

	public override TimerStyleType TimerStyleType
	{
		 get { } //Length: 8
	}

	public DataSummonPanels() { }

	public override Color get_BackgroundColor() { }

	public override Color get_ImageShadowColor() { }

	public override string get_NamePanel() { }

	public override Color get_ShadowColor() { }

	public override IReadOnlyList<IDataSummonCard> get_SummonCards() { }

	public override TimerStyleType get_TimerStyleType() { }

	internal void SetSummonCards(IEnumerable<DataSummonCard> cards) { }

}

