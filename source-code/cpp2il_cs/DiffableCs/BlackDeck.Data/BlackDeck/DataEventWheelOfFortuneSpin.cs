namespace BlackDeck;

public class DataEventWheelOfFortuneSpin : IDataEventWheelOfFortuneSpin, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly bool <IsGoldSpin>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Counter>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IReadOnlyList<IDataModelItem> <Reward>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ResourceType <Currency>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CurrencyAmount>k__BackingField; //Field offset: 0x24

	public override int Counter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ResourceType Currency
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int CurrencyAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsGoldSpin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override IReadOnlyList<IDataModelItem> Reward
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventWheelOfFortuneSpin(bool isGoldSpin, int counter, IReadOnlyList<IDataModelItem> reward, ResourceType currency, int currencyAmount) { }

	[CompilerGenerated]
	public override int get_Counter() { }

	[CompilerGenerated]
	public override ResourceType get_Currency() { }

	[CompilerGenerated]
	public override int get_CurrencyAmount() { }

	[CompilerGenerated]
	public override bool get_IsGoldSpin() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IReadOnlyList<IDataModelItem> get_Reward() { }

}

