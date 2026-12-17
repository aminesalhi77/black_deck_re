namespace BlackDeck.Data;

public class DataFeatureCardConverter : DataFeatureBase
{
	private DataFeatureCardCollection _dataFeatureCardCollection;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public IExpCard GetConverterResourceCard(int amount)
	{
		return null;
	}
}
