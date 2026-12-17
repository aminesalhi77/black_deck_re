using System;

namespace BlackDeck.Data;

public class DataFeatureMail : DataFeatureBase
{
	private DataFeatureTimer _dataFeatureTimer;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public bool IsLetterValid(IDataModelLetter dataLetter, DateTime? time = null)
	{
		return false;
	}
}
