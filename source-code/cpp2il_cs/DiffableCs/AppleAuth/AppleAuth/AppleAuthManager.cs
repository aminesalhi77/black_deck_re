namespace AppleAuth;

[Nullable(0)]
[NullableContext(1)]
public class AppleAuthManager : IAppleAuthManager
{

	public static bool IsCurrentPlatformSupported
	{
		 get { } //Length: 8
	}

	private static AppleAuthManager() { }

	public AppleAuthManager(IPayloadDeserializer payloadDeserializer) { }

	public static bool get_IsCurrentPlatformSupported() { }

	public override void GetCredentialState(string userId, Action<CredentialState> successCallback, Action<IAppleError> errorCallback) { }

	public override void LoginWithAppleId(LoginOptions options, Action<ICredential> successCallback, Action<IAppleError> errorCallback) { }

	public override void LoginWithAppleId(AppleAuthLoginArgs loginArgs, Action<ICredential> successCallback, Action<IAppleError> errorCallback) { }

	public override void QuickLogin(Action<ICredential> successCallback, Action<IAppleError> errorCallback) { }

	public override void QuickLogin(AppleAuthQuickLoginArgs quickLoginArgs, Action<ICredential> successCallback, Action<IAppleError> errorCallback) { }

	public override void SetCredentialsRevokedCallback(Action<String> credentialsRevokedCallback) { }

	public override void Update() { }

}

