namespace BlackDeck;

public interface IFeatureOfferwall : IFeature
{

	[PublicAPI]
	public bool IsConnected
	{
		 get { } //Length: 0
	}

	public bool get_IsConnected() { }

	[PublicAPI]
	public void Initialize() { }

	[NullableContext(1)]
	[PublicAPI]
	public void Open(string source, string placementId) { }

	[PublicAPI]
	public void Resume() { }

	public void ShowRewardInfoPopUp() { }

}

