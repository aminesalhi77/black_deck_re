namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureMail : DataFeatureBase
{
	private DataFeatureTimer _dataFeatureTimer; //Field offset: 0x20

	public DataFeatureMail() { }

	public bool IsLetterValid(IDataModelLetter dataLetter, Nullable<DateTime> time = null) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

