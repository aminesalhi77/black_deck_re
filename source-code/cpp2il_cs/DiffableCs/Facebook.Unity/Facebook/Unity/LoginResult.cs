namespace Facebook.Unity;

internal class LoginResult : ResultBase, ILoginResult, IResult
{
	public static readonly string UserIdKey; //Field offset: 0x0
	public static readonly string ExpirationTimestampKey; //Field offset: 0x8
	public static readonly string PermissionsKey; //Field offset: 0x10
	public static readonly string AccessTokenKey; //Field offset: 0x18
	public static readonly string GraphDomain; //Field offset: 0x20
	public static readonly string AuthTokenString; //Field offset: 0x28
	public static readonly string AuthNonce; //Field offset: 0x30
	[CompilerGenerated]
	private AccessToken <AccessToken>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private AuthenticationToken <AuthenticationToken>k__BackingField; //Field offset: 0x58

	public private override AccessToken AccessToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override AuthenticationToken AuthenticationToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static LoginResult() { }

	internal LoginResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public override AccessToken get_AccessToken() { }

	[CompilerGenerated]
	public override AuthenticationToken get_AuthenticationToken() { }

	[CompilerGenerated]
	private void set_AccessToken(AccessToken value) { }

	[CompilerGenerated]
	private void set_AuthenticationToken(AuthenticationToken value) { }

	public virtual string ToString() { }

}

