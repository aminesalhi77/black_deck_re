namespace Facebook.Unity;

internal class AccessTokenRefreshResult : ResultBase, IAccessTokenRefreshResult, IResult
{
	[CompilerGenerated]
	private AccessToken <AccessToken>k__BackingField; //Field offset: 0x50

	public private override AccessToken AccessToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public AccessTokenRefreshResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public override AccessToken get_AccessToken() { }

	[CompilerGenerated]
	private void set_AccessToken(AccessToken value) { }

	public virtual string ToString() { }

}

