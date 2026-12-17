namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelRewardActivity
{

	public bool IsClaim
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Rewards
	{
		 get { } //Length: 0
	}

	public bool get_IsClaim() { }

	public IReadOnlyList<IDataModelItem> get_Rewards() { }

}

