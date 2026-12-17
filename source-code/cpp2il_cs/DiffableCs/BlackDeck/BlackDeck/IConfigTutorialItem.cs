namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTutorialItem
{

	public TutorialArrowDirection ArrowDirection
	{
		 get { } //Length: 0
	}

	public Vector2 ArrowPosition
	{
		 get { } //Length: 0
	}

	public TutorialArrowType ArrowType
	{
		 get { } //Length: 0
	}

	public bool AutoPosition
	{
		 get { } //Length: 0
	}

	public bool CanInteract
	{
		 get { } //Length: 0
	}

	public string ID
	{
		 get { } //Length: 0
	}

	public Vector2 InfoPosition
	{
		 get { } //Length: 0
	}

	public string InfoText
	{
		 get { } //Length: 0
	}

	public bool MayBeMissing
	{
		 get { } //Length: 0
	}

	public bool PressToComplete
	{
		 get { } //Length: 0
	}

	public TutorialArrowDirection get_ArrowDirection() { }

	public Vector2 get_ArrowPosition() { }

	public TutorialArrowType get_ArrowType() { }

	public bool get_AutoPosition() { }

	public bool get_CanInteract() { }

	public string get_ID() { }

	public Vector2 get_InfoPosition() { }

	public string get_InfoText() { }

	public bool get_MayBeMissing() { }

	public bool get_PressToComplete() { }

}

