namespace BlackDeck;

[NullableContext(1)]
public interface IDataSummonPanel
{

	public Color BackgroundColor
	{
		 get { } //Length: 0
	}

	public Color ImageShadowColor
	{
		 get { } //Length: 0
	}

	public string NamePanel
	{
		 get { } //Length: 0
	}

	public Color ShadowColor
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSummonCard> SummonCards
	{
		 get { } //Length: 0
	}

	public TimerStyleType TimerStyleType
	{
		 get { } //Length: 0
	}

	public Color get_BackgroundColor() { }

	public Color get_ImageShadowColor() { }

	public string get_NamePanel() { }

	public Color get_ShadowColor() { }

	public IReadOnlyList<IDataSummonCard> get_SummonCards() { }

	public TimerStyleType get_TimerStyleType() { }

}

