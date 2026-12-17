using BlackDeck.Data;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Features;

public class FeatureWheelOfFortune : FeatureBase, IFeatureWheelOfFortune, IFeature
{
	private DataFeatureRank _dataFeatureRank;

	public override void OnInitialized()
	{
	}

	public bool IsLock()
	{
		return false;
	}

	public void ShowWheelOfFortunePopUp()
	{
	}

	public bool IsSilverSpinAvailable()
	{
		return false;
	}

	public UniTask<DataRequestWheelOfFortuneSpin> Spin(bool isGoldSpin)
	{
		return default;
	}
}
