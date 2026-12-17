using JetBrains.Annotations;

namespace BlackDeck;

public interface IFeatureOfferwall : IFeature
{
	[PublicAPI]
	bool IsConnected { get; }

	[PublicAPI]
	void Initialize();

	[PublicAPI]
	void Open(string source, string placementId);

	[PublicAPI]
	void Resume();

	void ShowRewardInfoPopUp();
}
