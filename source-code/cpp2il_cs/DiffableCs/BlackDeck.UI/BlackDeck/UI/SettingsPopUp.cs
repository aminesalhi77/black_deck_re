namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SettingsPopUp : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SubscriptionIAPData, Boolean> <>9__47_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateInfo>b__47_0(SubscriptionIAPData x) { }

	}

	[CompilerGenerated]
	private struct <OnFocusAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public SettingsPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private SwapStateButton soundCheckbox; //Field offset: 0x118
	[SerializeField]
	private SwapStateButton musicCheckbox; //Field offset: 0x120
	[SerializeField]
	private SwapStateButton notificationCheckbox; //Field offset: 0x128
	[SerializeField]
	private SwapStateButton hapticCheckbox; //Field offset: 0x130
	[SerializeField]
	private SwapStateButton googlePlayCheckbox; //Field offset: 0x138
	[SerializeField]
	private SwapStateButton appleSignInCheckbox; //Field offset: 0x140
	[SerializeField]
	private SwapStateButton facebookCheckbox; //Field offset: 0x148
	[SerializeField]
	private GameObject subscriptionState; //Field offset: 0x150
	[SerializeField]
	private GameObject changeServerState; //Field offset: 0x158
	[SerializeField]
	private GameObject googlePlayBtn; //Field offset: 0x160
	[SerializeField]
	private GameObject appleSignInBtn; //Field offset: 0x168
	[SerializeField]
	private GameObject restorePurchasesBtn; //Field offset: 0x170
	[SerializeField]
	private GameObject withdrawConsentBtn; //Field offset: 0x178
	[SerializeField]
	private TMP_Text changeServerText; //Field offset: 0x180
	[SerializeField]
	private TMP_Text playerIdText; //Field offset: 0x188
	[SerializeField]
	private RectTransform playerIdRect; //Field offset: 0x190
	[SerializeField]
	private TMP_Text versionText; //Field offset: 0x198
	private IFeatureLogin _featureLogin; //Field offset: 0x1A0
	private IFeatureApplication _featureApplication; //Field offset: 0x1A8
	private IFeatureFoil _featureFoil; //Field offset: 0x1B0
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x1B8
	private IFeatureIAP _featureIAP; //Field offset: 0x1C0
	private IFeatureRemoteNotifications _featureRemoteNotifications; //Field offset: 0x1C8

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SettingsPopUp() { }

	[CompilerGenerated]
	private void <OnAppleSignInTap>b__33_0() { }

	[CompilerGenerated]
	private void <OnFacebookTap>b__34_0() { }

	[CompilerGenerated]
	private void <OnGooglePlayTap>b__32_0() { }

	public virtual WindowType get_WindowType() { }

	public void OnAppleSignInTap() { }

	public void OnCancelSubscriptionTap() { }

	public void OnChangeServerTap() { }

	public void OnDeleteAccountTap() { }

	public void OnDiscordTap() { }

	public void OnFacebookTap() { }

	private void OnFocus() { }

	[AsyncStateMachine(typeof(<OnFocusAsync>d__46))]
	private UniTaskVoid OnFocusAsync(CancellationToken token) { }

	public void OnGooglePlayTap() { }

	public void OnHapticTap() { }

	public void OnLanguageSelectionTap() { }

	private void OnLoginOrLogout(LoginSourceType sourceType, IAuthProvider provider) { }

	public void OnMusicTap() { }

	public void OnNotificationTap() { }

	protected virtual void OnOpen() { }

	public void OnPlayerIdTap() { }

	public void OnPrivacyTap() { }

	public void OnRestorePurchasesTap() { }

	public void OnSoundTap() { }

	public void OnSupportTap() { }

	public void OnTermsTap() { }

	public void OnWithdrawConsentTap() { }

	protected virtual void ResetWindow() { }

	private void UpdateCheckboxes() { }

	private void UpdateConnects() { }

	private void UpdateInfo() { }

	private void UpdateIsBetaAvailableInfo() { }

}

