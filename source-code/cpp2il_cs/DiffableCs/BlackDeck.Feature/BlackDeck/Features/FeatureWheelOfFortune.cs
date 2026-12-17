namespace BlackDeck.Features;

public class FeatureWheelOfFortune : FeatureBase, IFeatureWheelOfFortune, IFeature
{
	[Nullable(1)]
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x10

	public FeatureWheelOfFortune() { }

	public override bool IsLock() { }

	public override bool IsSilverSpinAvailable() { }

	public virtual void OnInitialized() { }

	public override void ShowWheelOfFortunePopUp() { }

	public override UniTask<DataRequestWheelOfFortuneSpin> Spin(bool isGoldSpin) { }

}

