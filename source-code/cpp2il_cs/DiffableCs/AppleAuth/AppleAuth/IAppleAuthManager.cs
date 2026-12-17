namespace AppleAuth;

[NullableContext(1)]
public interface IAppleAuthManager
{

	public void GetCredentialState(string userId, Action<CredentialState> successCallback, Action<IAppleError> errorCallback) { }

	[Obsolete("This method is deprecated and will be removed soon. Please provide an instance of AppleAuthLoginArgs to LoginWithAppleId with the LoginOptions instead.")]
	public void LoginWithAppleId(LoginOptions options, Action<ICredential> successCallback, Action<IAppleError> errorCallback) { }

	public void LoginWithAppleId(AppleAuthLoginArgs loginArgs, Action<ICredential> successCallback, Action<IAppleError> errorCallback) { }

	[Obsolete("This method is deprecated and will be removed soon. Please provide an empty instance of AppleAuthQuickLoginArgs to QuickLogin.")]
	public void QuickLogin(Action<ICredential> successCallback, Action<IAppleError> errorCallback) { }

	public void QuickLogin(AppleAuthQuickLoginArgs quickLoginArgs, Action<ICredential> successCallback, Action<IAppleError> errorCallback) { }

	public void SetCredentialsRevokedCallback(Action<String> credentialsRevokedCallback) { }

	public void Update() { }

}

