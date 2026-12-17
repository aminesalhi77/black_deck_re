namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureMoneyBox : IFeature
{

	public int Amount
	{
		 get { } //Length: 0
	}

	public int get_Amount() { }

	public IEventTime GetEventTimer() { }

	public MoneyBoxProgressData GetProgressData() { }

	public bool IsActive() { }

	public UniTask ShowIncrementMoneyBoxPopUp(bool isIncrease, IWidget widget) { }

	public void ShowMoneyBoxOffer() { }

}

