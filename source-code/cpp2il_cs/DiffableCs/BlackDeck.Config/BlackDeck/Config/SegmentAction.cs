namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class SegmentAction : ISegmentAction
{
	[SerializeField]
	private ESegmentActionType actionType; //Field offset: 0x10
	[SerializeField]
	private string modifierID; //Field offset: 0x18
	[SerializeField]
	private string offerName; //Field offset: 0x20
	[SerializeField]
	private float weightModifier; //Field offset: 0x28
	[SerializeField]
	private int delay; //Field offset: 0x2C
	[SerializeField]
	private string triggerID; //Field offset: 0x30
	[SerializeField]
	private string statistic; //Field offset: 0x38
	[SerializeField]
	private int statisitcValue; //Field offset: 0x40
	[SerializeField]
	private string offerGroup; //Field offset: 0x48

	public override ESegmentActionType ActionType
	{
		 get { } //Length: 8
	}

	public override int Delay
	{
		 get { } //Length: 8
	}

	public override string ModifierID
	{
		 get { } //Length: 8
	}

	public override string OfferGroup
	{
		 get { } //Length: 8
	}

	public override string OfferName
	{
		 get { } //Length: 8
	}

	public override string Statistic
	{
		 get { } //Length: 8
	}

	public override int StatisticValue
	{
		 get { } //Length: 8
	}

	public override string TriggerID
	{
		 get { } //Length: 8
	}

	public override float WeightModifier
	{
		 get { } //Length: 8
	}

	public SegmentAction() { }

	public override ESegmentActionType get_ActionType() { }

	public override int get_Delay() { }

	public override string get_ModifierID() { }

	public override string get_OfferGroup() { }

	public override string get_OfferName() { }

	public override string get_Statistic() { }

	public override int get_StatisticValue() { }

	public override string get_TriggerID() { }

	public override float get_WeightModifier() { }

}

