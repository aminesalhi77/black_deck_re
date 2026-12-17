namespace BlackDeck.Data;

public class DataRequestLuckyBoardSpin : BaseRequest<DataRequestLuckyBoardSpin, DataRequestLuckyBoardSpinResult>
{
	public string LootPackageId { get; }

	public int RewardIndex { get; }

	public DataRequestLuckyBoardSpin(string lootPackageId, int rewardIndex)
	{
	}
}
