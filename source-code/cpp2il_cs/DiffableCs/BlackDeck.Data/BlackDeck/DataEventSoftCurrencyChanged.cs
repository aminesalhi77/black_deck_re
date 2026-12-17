namespace BlackDeck;

public class DataEventSoftCurrencyChanged : IDataEventSoftCurrencyChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <SoftCurrencyId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <NewValue>k__BackingField; //Field offset: 0x1C

	public override int Count
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int NewValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string SoftCurrencyId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventSoftCurrencyChanged(string softCurrencyId, int count, int newValue) { }

	[CompilerGenerated]
	public override int get_Count() { }

	[CompilerGenerated]
	public override int get_NewValue() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_SoftCurrencyId() { }

}

