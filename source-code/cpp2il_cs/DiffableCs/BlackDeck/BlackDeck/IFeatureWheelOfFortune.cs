namespace BlackDeck;

public interface IFeatureWheelOfFortune : IFeature
{

	public bool IsLock() { }

	public bool IsSilverSpinAvailable() { }

	public void ShowWheelOfFortunePopUp() { }

	public UniTask<DataRequestWheelOfFortuneSpin> Spin(bool isGoldSpin) { }

}

