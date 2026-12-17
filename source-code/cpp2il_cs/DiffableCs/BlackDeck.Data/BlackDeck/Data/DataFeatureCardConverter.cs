namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCardConverter : DataFeatureBase
{
	private DataFeatureCardCollection _dataFeatureCardCollection; //Field offset: 0x20

	public DataFeatureCardConverter() { }

	public IExpCard GetConverterResourceCard(int amount) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

