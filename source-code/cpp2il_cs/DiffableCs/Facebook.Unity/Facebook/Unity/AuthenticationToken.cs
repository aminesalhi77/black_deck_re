namespace Facebook.Unity;

public class AuthenticationToken
{
	[CompilerGenerated]
	private string <TokenString>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Nonce>k__BackingField; //Field offset: 0x18

	public private string Nonce
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string TokenString
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal AuthenticationToken(string tokenString, string nonce) { }

	[CompilerGenerated]
	public string get_Nonce() { }

	[CompilerGenerated]
	public string get_TokenString() { }

	[CompilerGenerated]
	private void set_Nonce(string value) { }

	[CompilerGenerated]
	private void set_TokenString(string value) { }

	public virtual string ToString() { }

}

