namespace System.Net;

[Obsolete("This class has been deprecated. Please use WebRequest.DefaultWebProxy instead to access and set the global default proxy. Use 'null' instead of GetEmptyWebProxy. https://go.microsoft.com/fwlink/?linkid=14202")]
public class GlobalProxySelection
{
	public static IWebProxy Select
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static IWebProxy GetEmptyWebProxy()
	{
		return null;
	}
}
