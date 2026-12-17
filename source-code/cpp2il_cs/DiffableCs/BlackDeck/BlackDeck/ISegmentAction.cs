namespace BlackDeck;

[NullableContext(1)]
public interface ISegmentAction
{

	public ESegmentActionType ActionType
	{
		 get { } //Length: 0
	}

	public int Delay
	{
		 get { } //Length: 0
	}

	public string ModifierID
	{
		 get { } //Length: 0
	}

	public string OfferGroup
	{
		 get { } //Length: 0
	}

	public string OfferName
	{
		 get { } //Length: 0
	}

	public string Statistic
	{
		 get { } //Length: 0
	}

	public int StatisticValue
	{
		 get { } //Length: 0
	}

	public string TriggerID
	{
		 get { } //Length: 0
	}

	public float WeightModifier
	{
		 get { } //Length: 0
	}

	public ESegmentActionType get_ActionType() { }

	public int get_Delay() { }

	public string get_ModifierID() { }

	public string get_OfferGroup() { }

	public string get_OfferName() { }

	public string get_Statistic() { }

	public int get_StatisticValue() { }

	public string get_TriggerID() { }

	public float get_WeightModifier() { }

}

