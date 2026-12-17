namespace AppleAuth.Native;

[Nullable(0)]
[NullableContext(1)]
internal class AppleIDCredential : IAppleIDCredential, ICredential, ISerializationCallbackReceiver
{
	public string _base64IdentityToken; //Field offset: 0x10
	public string _base64AuthorizationCode; //Field offset: 0x18
	public string _state; //Field offset: 0x20
	public string _user; //Field offset: 0x28
	public String[] _authorizedScopes; //Field offset: 0x30
	public bool _hasFullName; //Field offset: 0x38
	public FullPersonName _fullName; //Field offset: 0x40
	public string _email; //Field offset: 0x48
	public int _realUserStatus; //Field offset: 0x50
	private Byte[] _identityToken; //Field offset: 0x58
	private Byte[] _authorizationCode; //Field offset: 0x60

	public override Byte[] AuthorizationCode
	{
		 get { } //Length: 8
	}

	public override String[] AuthorizedScopes
	{
		 get { } //Length: 8
	}

	public override string Email
	{
		 get { } //Length: 8
	}

	public override IPersonName FullName
	{
		 get { } //Length: 8
	}

	public override Byte[] IdentityToken
	{
		 get { } //Length: 8
	}

	public override RealUserStatus RealUserStatus
	{
		 get { } //Length: 8
	}

	public override string State
	{
		 get { } //Length: 8
	}

	public override string User
	{
		 get { } //Length: 8
	}

	public AppleIDCredential() { }

	public override Byte[] get_AuthorizationCode() { }

	public override String[] get_AuthorizedScopes() { }

	public override string get_Email() { }

	public override IPersonName get_FullName() { }

	public override Byte[] get_IdentityToken() { }

	public override RealUserStatus get_RealUserStatus() { }

	public override string get_State() { }

	public override string get_User() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

