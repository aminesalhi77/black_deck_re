namespace Facebook.Unity;

internal abstract class MethodCall
{
	[CompilerGenerated]
	private string <MethodName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private FacebookDelegate<T> <Callback>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private FacebookBase <FacebookImpl>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private MethodArguments <Parameters>k__BackingField; //Field offset: 0x0

	public FacebookDelegate<T> Callback
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected FacebookBase FacebookImpl
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private string MethodName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected MethodArguments Parameters
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MethodCall`1(FacebookBase facebookImpl, string methodName) { }

	public abstract void Call(MethodArguments args = null) { }

	[CompilerGenerated]
	protected FacebookDelegate<T> get_Callback() { }

	[CompilerGenerated]
	public string get_MethodName() { }

	[CompilerGenerated]
	public void set_Callback(FacebookDelegate<T> value) { }

	[CompilerGenerated]
	protected void set_FacebookImpl(FacebookBase value) { }

	[CompilerGenerated]
	private void set_MethodName(string value) { }

	[CompilerGenerated]
	protected void set_Parameters(MethodArguments value) { }

}

