namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public class CTWebClient : WebClient
{
	[CompilerGenerated]
	private int <Timeout>k__BackingField; //Field offset: 0x154
	[CompilerGenerated]
	private int <ConnectionLimit>k__BackingField; //Field offset: 0x158

	public int ConnectionLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int Timeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public CTWebClient() { }

	public CTWebClient(int timeout, int connectionLimit = 20) { }

	public WebRequest CTGetWebRequest(string uri) { }

	[CompilerGenerated]
	public int get_ConnectionLimit() { }

	[CompilerGenerated]
	public int get_Timeout() { }

	protected virtual WebRequest GetWebRequest(Uri uri) { }

	[CompilerGenerated]
	public void set_ConnectionLimit(int value) { }

	[CompilerGenerated]
	public void set_Timeout(int value) { }

}

