namespace BlackDeck;

public interface IDataOfferInactive : IDataOfferBase
{

	public int DaysInactive
	{
		 get { } //Length: 0
	}

	public int get_DaysInactive() { }

}

