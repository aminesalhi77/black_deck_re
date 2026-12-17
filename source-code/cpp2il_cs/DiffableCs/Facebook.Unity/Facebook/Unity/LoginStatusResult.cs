namespace Facebook.Unity;

internal class LoginStatusResult : LoginResult, ILoginStatusResult, ILoginResult, IResult
{
	public static readonly string FailedKey; //Field offset: 0x0
	[CompilerGenerated]
	private bool <Failed>k__BackingField; //Field offset: 0x60

	public private override bool Failed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private static LoginStatusResult() { }

	internal LoginStatusResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public override bool get_Failed() { }

	[CompilerGenerated]
	private void set_Failed(bool value) { }

	public virtual string ToString() { }

}

