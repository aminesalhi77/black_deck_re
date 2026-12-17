using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Crosstales.Common.Util;

public abstract class NetworkHelper
{
	protected const string file_prefix = "file://";

	protected const string content_prefix = "content://";

	public static bool isInternetAvailable => false;

	public static bool OpenURL(string url)
	{
		return false;
	}

	public static bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		return false;
	}

	public static string ValidURLFromFilePath(string path)
	{
		return null;
	}

	public static string CleanUrl(string url, bool removeProtocol = true, bool removeWWW = true, bool removeSlash = true)
	{
		return null;
	}

	public static bool isValidURL(string url)
	{
		return false;
	}

	public static string GetIP(string host)
	{
		return null;
	}

	private static void openURL(string url)
	{
	}
}
