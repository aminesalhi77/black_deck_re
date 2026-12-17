namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public abstract class NetworkHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<X509ChainStatus, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <RemoteCertificateValidationCallback>b__5_0(X509ChainStatus t) { }

	}

	protected const string file_prefix = "file://"; //Field offset: 0x0
	protected const string content_prefix = "content://"; //Field offset: 0x0

	public static bool isInternetAvailable
	{
		 get { } //Length: 92
	}

	protected NetworkHelper() { }

	public static string CleanUrl(string url, bool removeProtocol = true, bool removeWWW = true, bool removeSlash = true) { }

	public static bool get_isInternetAvailable() { }

	public static string GetIP(string host) { }

	public static bool isValidURL(string url) { }

	private static void openURL(string url) { }

	public static bool OpenURL(string url) { }

	public static bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	public static string ValidURLFromFilePath(string path) { }

}

