namespace Facebook.Unity.Mobile.IOS;

internal class IOSFacebook : MobileFacebook
{
	private class NativeDict
	{
		[CompilerGenerated]
		private int <NumEntries>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private String[] <Keys>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private String[] <Values>k__BackingField; //Field offset: 0x20

		public String[] Keys
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public int NumEntries
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public String[] Values
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public NativeDict() { }

		[CompilerGenerated]
		public String[] get_Keys() { }

		[CompilerGenerated]
		public int get_NumEntries() { }

		[CompilerGenerated]
		public String[] get_Values() { }

		[CompilerGenerated]
		public void set_Keys(String[] value) { }

		[CompilerGenerated]
		public void set_NumEntries(int value) { }

		[CompilerGenerated]
		public void set_Values(String[] value) { }

	}

	private bool limitEventUsage; //Field offset: 0x28
	private IIOSWrapper iosWrapper; //Field offset: 0x30
	private string userID; //Field offset: 0x38

	public virtual bool LimitEventUsage
	{
		 get { } //Length: 8
		 set { } //Length: 180
	}

	public virtual bool LoggedIn
	{
		 get { } //Length: 208
	}

	public virtual string SDKName
	{
		 get { } //Length: 64
	}

	public virtual string SDKVersion
	{
		 get { } //Length: 164
	}

	public IOSFacebook() { }

	public IOSFacebook(IIOSWrapper iosWrapper, CallbackManager callbackManager) { }

	public virtual void ActivateApp(string appId) { }

	private int AddCallback(FacebookDelegate<T> callback) { }

	public virtual void AppEventsLogEvent(string logEvent, Nullable<Single> valueToSum, Dictionary<String, Object> parameters) { }

	public virtual void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<String, Object> parameters) { }

	public virtual void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<String> to, IEnumerable<Object> filters, IEnumerable<String> excludeIds, Nullable<Int32> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public virtual void ChooseGamingContext(List<String> filters, int minSize, int maxSize, FacebookDelegate<IChooseGamingContextResult> callback) { }

	public virtual void CreateGamingContext(string playerID, FacebookDelegate<ICreateGamingContextResult> callback) { }

	public virtual AuthenticationToken CurrentAuthenticationToken() { }

	public virtual Profile CurrentProfile() { }

	public virtual void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public virtual void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	public virtual bool get_LimitEventUsage() { }

	public virtual bool get_LoggedIn() { }

	public virtual string get_SDKName() { }

	public virtual string get_SDKVersion() { }

	public virtual void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public virtual void GetCurrentGamingContext(FacebookDelegate<IGetCurrentGamingContextResult> callback) { }

	public virtual void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	private static IIOSWrapper GetIOSWrapper() { }

	public virtual void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public void Init(string appId, bool frictionlessRequests, string iosURLSuffix, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete) { }

	public virtual bool IsImplicitPurchaseLoggingEnabled() { }

	public virtual void LogInWithPublishPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogInWithReadPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogOut() { }

	private static NativeDict MarshallDict(Dictionary<String, Object> dict) { }

	public virtual void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public virtual void set_LimitEventUsage(bool value) { }

	public virtual void SetAutoLogAppEventsEnabled(bool autoLogAppEventsEnabled) { }

	public virtual void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public virtual void SwitchGamingContext(string gamingContextID, FacebookDelegate<ISwitchGamingContextResult> callback) { }

	public virtual void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public virtual void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

}

