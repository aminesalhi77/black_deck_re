namespace AppleAuth.Native;

[Nullable(0)]
[NullableContext(1)]
internal class LoginWithAppleIdResponse : ILoginWithAppleIdResponse, ISerializationCallbackReceiver
{
	public bool _success; //Field offset: 0x10
	public bool _hasAppleIdCredential; //Field offset: 0x11
	public bool _hasPasswordCredential; //Field offset: 0x12
	public bool _hasError; //Field offset: 0x13
	public AppleIDCredential _appleIdCredential; //Field offset: 0x18
	public PasswordCredential _passwordCredential; //Field offset: 0x20
	public AppleError _error; //Field offset: 0x28

	public override IAppleIDCredential AppleIDCredential
	{
		 get { } //Length: 8
	}

	public override IAppleError Error
	{
		 get { } //Length: 8
	}

	public override IPasswordCredential PasswordCredential
	{
		 get { } //Length: 8
	}

	public override bool Success
	{
		 get { } //Length: 8
	}

	public LoginWithAppleIdResponse() { }

	public override IAppleIDCredential get_AppleIDCredential() { }

	public override IAppleError get_Error() { }

	public override IPasswordCredential get_PasswordCredential() { }

	public override bool get_Success() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

