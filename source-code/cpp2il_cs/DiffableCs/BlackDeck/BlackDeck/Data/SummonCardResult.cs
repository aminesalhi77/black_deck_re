namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class SummonCardResult : BaseResult
{
	[CompilerGenerated]
	private IReadOnlyList<SummonCardItem> <SummonedItems>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IReadOnlyDictionary<String, Int32> <SummonIndexHistory>k__BackingField; //Field offset: 0x20

	public IReadOnlyList<SummonCardItem> SummonedItems
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IReadOnlyDictionary<String, Int32> SummonIndexHistory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SummonCardResult() { }

	[CompilerGenerated]
	public IReadOnlyList<SummonCardItem> get_SummonedItems() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<String, Int32> get_SummonIndexHistory() { }

	[CompilerGenerated]
	public void set_SummonedItems(IReadOnlyList<SummonCardItem> value) { }

	[CompilerGenerated]
	public void set_SummonIndexHistory(IReadOnlyDictionary<String, Int32> value) { }

}

