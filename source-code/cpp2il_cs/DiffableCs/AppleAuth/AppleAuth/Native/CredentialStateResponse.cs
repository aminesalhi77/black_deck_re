namespace AppleAuth.Native;

internal class CredentialStateResponse : ICredentialStateResponse, ISerializationCallbackReceiver
{
	public bool _success; //Field offset: 0x10
	public bool _hasCredentialState; //Field offset: 0x11
	public bool _hasError; //Field offset: 0x12
	public int _credentialState; //Field offset: 0x14
	[Nullable(1)]
	public AppleError _error; //Field offset: 0x18

	public override CredentialState CredentialState
	{
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override IAppleError Error
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override bool Success
	{
		 get { } //Length: 8
	}

	public CredentialStateResponse() { }

	public override CredentialState get_CredentialState() { }

	[NullableContext(1)]
	public override IAppleError get_Error() { }

	public override bool get_Success() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

