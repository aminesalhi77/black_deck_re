namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureLuckyBoard : IFeature
{

	public int BestRewardId
	{
		 get { } //Length: 0
	}

	public bool IsFreeSpin
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IGameItemWeight> Items
	{
		 get { } //Length: 0
	}

	public UniTask<DataRequestLuckyBoardSpinResult> ApplyLoot(int rewardId, CancellationToken token) { }

	public int get_BestRewardId() { }

	public bool get_IsFreeSpin() { }

	public IReadOnlyList<IGameItemWeight> get_Items() { }

	[NullableContext(0)]
	public UniTask<Int32> Spin(RectTransform rectTransform, CancellationToken token) { }

	public void Triggered(string groupId) { }

	public UniTask TryShowLuckyBord(CancellationToken token) { }

}

