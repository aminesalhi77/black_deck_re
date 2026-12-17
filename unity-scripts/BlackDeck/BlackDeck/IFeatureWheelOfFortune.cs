using BlackDeck.Data;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureWheelOfFortune : IFeature
{
	bool IsLock();

	void ShowWheelOfFortunePopUp();

	bool IsSilverSpinAvailable();

	UniTask<DataRequestWheelOfFortuneSpin> Spin(bool isGoldSpin);
}
