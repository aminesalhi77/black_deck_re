namespace SayKitInternal;

[NullableContext(1)]
public interface ISayKitBridgeCallbacks
{

	public void OnAdDisplayed(string type, string adInfo) { }

	public void OnAdRevenuePaid(string type, string adRevenueInfo) { }

	public void OnAdShown(string type, string time, string network, string creativeId) { }

	public void OnDeepLinkReceived(string data) { }

	public void OnInAppProductChecked(string json) { }

	public void OnInitStateChanged(int number, float progress) { }

	public void OnInterstitialClosed() { }

	public void OnLocalizationsUpdated(string data) { }

	public void OnNonConfirmedPurchaseReceived() { }

	public void OnNotificationTokenReceived(string token) { }

	public void OnOfferwallRewardReceived(string data) { }

	public void OnRemoteConfigUpdated(string path) { }

	public void OnRewardedClosed(bool rewarded) { }

	public void OnSayCatalogueShown(string placement) { }

	public void OnSupportRequestSubmitted(bool result) { }

}

