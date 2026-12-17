namespace BlackDeck;

public interface IFeatureLoading : IFeature, ILoading
{

	public bool IsLoadingComplete
	{
		 get { } //Length: 0
	}

	public bool get_IsLoadingComplete() { }

}

