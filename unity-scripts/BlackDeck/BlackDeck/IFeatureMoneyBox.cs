using BlackDeck.UI;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureMoneyBox : IFeature
{
	int Amount { get; }

	bool IsActive();

	MoneyBoxProgressData GetProgressData();

	IEventTime GetEventTimer();

	UniTask ShowIncrementMoneyBoxPopUp(bool isIncrease, IWidget widget);

	void ShowMoneyBoxOffer();
}
