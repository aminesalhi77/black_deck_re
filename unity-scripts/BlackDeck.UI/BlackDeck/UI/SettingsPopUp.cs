using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SettingsPopUp : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnFocusAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public SettingsPopUp _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[SerializeField]
	private SwapStateButton soundCheckbox;

	[SerializeField]
	private SwapStateButton musicCheckbox;

	[SerializeField]
	private SwapStateButton notificationCheckbox;

	[SerializeField]
	private SwapStateButton hapticCheckbox;

	[SerializeField]
	private SwapStateButton googlePlayCheckbox;

	[SerializeField]
	private SwapStateButton appleSignInCheckbox;

	[SerializeField]
	private SwapStateButton facebookCheckbox;

	[SerializeField]
	private GameObject subscriptionState;

	[SerializeField]
	private GameObject changeServerState;

	[SerializeField]
	private GameObject googlePlayBtn;

	[SerializeField]
	private GameObject appleSignInBtn;

	[SerializeField]
	private GameObject restorePurchasesBtn;

	[SerializeField]
	private GameObject withdrawConsentBtn;

	[SerializeField]
	private TMP_Text changeServerText;

	[SerializeField]
	private TMP_Text playerIdText;

	[SerializeField]
	private RectTransform playerIdRect;

	[SerializeField]
	private TMP_Text versionText;

	private IFeatureLogin _featureLogin;

	private IFeatureApplication _featureApplication;

	private IFeatureFoil _featureFoil;

	private IFeatureSubscribe _featureSubscribe;

	private IFeatureIAP _featureIAP;

	private IFeatureRemoteNotifications _featureRemoteNotifications;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnSoundTap()
	{
	}

	public void OnMusicTap()
	{
	}

	public void OnNotificationTap()
	{
	}

	public void OnHapticTap()
	{
	}

	public void OnLanguageSelectionTap()
	{
	}

	public void OnGooglePlayTap()
	{
	}

	public void OnAppleSignInTap()
	{
	}

	public void OnFacebookTap()
	{
	}

	public void OnSupportTap()
	{
	}

	public void OnDiscordTap()
	{
	}

	public void OnRestorePurchasesTap()
	{
	}

	public void OnCancelSubscriptionTap()
	{
	}

	public void OnChangeServerTap()
	{
	}

	public void OnDeleteAccountTap()
	{
	}

	public void OnWithdrawConsentTap()
	{
	}

	public void OnPrivacyTap()
	{
	}

	public void OnTermsTap()
	{
	}

	public void OnPlayerIdTap()
	{
	}

	private void OnFocus()
	{
	}

	[AsyncStateMachine(typeof(_003COnFocusAsync_003Ed__46))]
	private UniTaskVoid OnFocusAsync(CancellationToken token)
	{
		return default;
	}

	private void UpdateInfo()
	{
	}

	private void UpdateIsBetaAvailableInfo()
	{
	}

	private void UpdateCheckboxes()
	{
	}

	private void UpdateConnects()
	{
	}

	private void OnLoginOrLogout(ConfigEnums.LoginSourceType sourceType, IAuthProvider provider)
	{
	}
}
