namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class WheelOfFortuneSpinResult : BaseResult
{
	[CompilerGenerated]
	private int <RewardId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IReadOnlyList<IDataModelItem> <Reward>k__BackingField; //Field offset: 0x20

	public IReadOnlyList<IDataModelItem> Reward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int RewardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public WheelOfFortuneSpinResult() { }

	[CompilerGenerated]
	public IReadOnlyList<IDataModelItem> get_Reward() { }

	[CompilerGenerated]
	public int get_RewardId() { }

	[CompilerGenerated]
	public void set_Reward(IReadOnlyList<IDataModelItem> value) { }

	[CompilerGenerated]
	public void set_RewardId(int value) { }

}

