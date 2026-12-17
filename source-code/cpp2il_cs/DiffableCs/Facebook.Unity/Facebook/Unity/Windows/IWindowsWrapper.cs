namespace Facebook.Unity.Windows;

internal interface IWindowsWrapper
{

	public void ConsumePurchase(string productToken, string callbackId, CallbackManager callbackManager) { }

	public void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<String, String> data, string callbackId, CallbackManager callbackManager) { }

	public void CurrentProfile(string callbackId, CallbackManager callbackManager) { }

	public void Deinit() { }

	public void DeleteFriendFinderInvitation(string invitationId, string callbackId, CallbackManager callbackManager) { }

	public void GetCatalog(string callbackId, CallbackManager callbackManager) { }

	public void GetFriendFinderInvitations(string callbackId, CallbackManager callbackManager) { }

	public void GetPurchases(string callbackId, CallbackManager callbackManager) { }

	public void GetTournament(string callbackId, CallbackManager callbackManager) { }

	public void GetUserLocale(string callbackId, CallbackManager callbackManager) { }

	public bool Init(string appId, string clientToken) { }

	public bool IsLoggedIn() { }

	public void LoadInterstitialAd(string placementID, string callbackId, CallbackManager callbackManager) { }

	public void LoadRewardedVideo(string placementID, string callbackId, CallbackManager callbackManager) { }

	public void LogInWithScopes(IEnumerable<String> scope, string callbackId, CallbackManager callbackManager) { }

	public void LogOut() { }

	public void OpenFriendFinderDialog(string callbackId, CallbackManager callbackManager) { }

	public void PostSessionScore(int score, string callbackId, CallbackManager callbackManager) { }

	public void PostTournamentScore(int score, string callbackId, CallbackManager callbackManager) { }

	public void Purchase(string productID, string developerPayload, string callbackId, CallbackManager callbackManager) { }

	public void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, string callbackId, CallbackManager callbackManager) { }

	public void ShareTournament(int score, Dictionary<String, String> data, string callbackId, CallbackManager callbackManager) { }

	public void ShowInterstitialAd(string placementID, string callbackId, CallbackManager callbackManager) { }

	public void ShowRewardedVideo(string placementID, string callbackId, CallbackManager callbackManager) { }

	public void Tick() { }

	public void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, string callbackId, string travelId, CallbackManager callbackManager) { }

	public void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, string callbackId, string travelId, CallbackManager callbackManager) { }

}

