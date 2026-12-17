namespace BlackDeck.Data;

public class DataEventAdRewardsNotEnoughShowed : IDataEventAdRewardsNotEnoughShowed, IDataEventBase, IEventBase
{
	public int RefillAmount; //Field offset: 0x10

	private override int BlackDeck.IDataEventAdRewardsNotEnoughShowed.RefillAmount
	{
		private get { } //Length: 8
	}

	public DataEventAdRewardsNotEnoughShowed() { }

	private override int BlackDeck.IDataEventAdRewardsNotEnoughShowed.get_RefillAmount() { }

}

