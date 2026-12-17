namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestLuckyBoardSpin : BaseRequest<DataRequestLuckyBoardSpin, DataRequestLuckyBoardSpinResult>
{
	[CompilerGenerated]
	private readonly string <LootPackageId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <RewardIndex>k__BackingField; //Field offset: 0x50

	public string LootPackageId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int RewardIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestLuckyBoardSpin(string lootPackageId, int rewardIndex) { }

	[CompilerGenerated]
	public string get_LootPackageId() { }

	[CompilerGenerated]
	public int get_RewardIndex() { }

}

