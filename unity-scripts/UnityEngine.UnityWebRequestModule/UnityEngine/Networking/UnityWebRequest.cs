using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine.Bindings;

namespace UnityEngine.Networking;

[StructLayout((LayoutKind)0)]
[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequest.h")]
public class UnityWebRequest : IDisposable
{
	internal enum UnityWebRequestMethod
	{
		Get = 0,
		Post = 1,
		Put = 2,
		Head = 3,
		Custom = 4
	}

	internal enum UnityWebRequestError
	{
		OK = 0,
		OKCached = 1,
		Unknown = 2,
		SDKError = 3,
		UnsupportedProtocol = 4,
		MalformattedUrl = 5,
		CannotResolveProxy = 6,
		CannotResolveHost = 7,
		CannotConnectToHost = 8,
		AccessDenied = 9,
		GenericHttpError = 10,
		WriteError = 11,
		ReadError = 12,
		OutOfMemory = 13,
		Timeout = 14,
		HTTPPostError = 15,
		SSLCannotConnect = 16,
		Aborted = 17,
		TooManyRedirects = 18,
		ReceivedNoData = 19,
		SSLNotSupported = 20,
		FailedToSendData = 21,
		FailedToReceiveData = 22,
		SSLCertificateError = 23,
		SSLCipherNotAvailable = 24,
		SSLCACertError = 25,
		UnrecognizedContentEncoding = 26,
		LoginFailed = 27,
		SSLShutdownFailed = 28,
		RedirectLimitInvalid = 29,
		InvalidRedirect = 30,
		CannotModifyRequest = 31,
		HeaderNameContainsInvalidCharacters = 32,
		HeaderValueContainsInvalidCharacters = 33,
		CannotOverrideSystemHeaders = 34,
		AlreadySent = 35,
		InvalidMethod = 36,
		NotImplemented = 37,
		NoInternetConnection = 38,
		DataProcessingError = 39,
		InsecureConnectionNotAllowed = 40
	}

	public enum Result
	{
		InProgress = 0,
		Success = 1,
		ConnectionError = 2,
		ProtocolError = 3,
		DataProcessingError = 4
	}

	[NonSerialized]
	internal IntPtr m_Ptr;

	[NonSerialized]
	internal DownloadHandler m_DownloadHandler;

	[NonSerialized]
	internal UploadHandler m_UploadHandler;

	[NonSerialized]
	internal CertificateHandler m_CertificateHandler;

	[NonSerialized]
	internal Uri m_Uri;

	public const string kHttpVerbGET = "GET";

	public const string kHttpVerbHEAD = "HEAD";

	public const string kHttpVerbPOST = "POST";

	public const string kHttpVerbPUT = "PUT";

	public const string kHttpVerbCREATE = "CREATE";

	public const string kHttpVerbDELETE = "DELETE";

	public bool disposeCertificateHandlerOnDispose { get; set; }

	public bool disposeDownloadHandlerOnDispose { get; set; }

	public bool disposeUploadHandlerOnDispose { get; set; }

	public string method
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string error => null;

	private bool use100Continue
	{
		set
		{
		}
	}

	public bool useHttpContinue
	{
		set
		{
		}
	}

	public string url
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Uri uri
	{
		set
		{
		}
	}

	public long responseCode => 0L;

	public float uploadProgress => 0f;

	public bool isModifiable
	{
		[NativeMethod("IsModifiable")]
		get
		{
			return false;
		}
	}

	public bool isDone => false;

	[Obsolete("UnityWebRequest.isNetworkError is deprecated. Use (UnityWebRequest.result == UnityWebRequest.Result.ConnectionError) instead.", false)]
	public bool isNetworkError => false;

	public Result result
	{
		[NativeMethod("GetResult")]
		get
		{
			return Result.InProgress;
		}
	}

	public ulong downloadedBytes => 0uL;

	public int redirectLimit
	{
		set
		{
		}
	}

	public UploadHandler uploadHandler
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DownloadHandler downloadHandler
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public CertificateHandler certificateHandler
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int timeout
	{
		set
		{
		}
	}

	[NativeMethod(IsThreadSafe = true)]
	[NativeConditional("ENABLE_UNITYWEBREQUEST")]
	private static string GetWebErrorString(UnityWebRequestError err)
	{
		return null;
	}

	[VisibleToOtherModules]
	internal static string GetHTTPStatusString(long responseCode)
	{
		return null;
	}

	[NativeThrows]
	internal static IntPtr Create()
	{
		return (IntPtr)0;
	}

	[NativeMethod(IsThreadSafe = true)]
	private void Release()
	{
	}

	internal void InternalDestroy()
	{
	}

	private void InternalSetDefaults()
	{
	}

	public UnityWebRequest()
	{
	}

	public UnityWebRequest(string url)
	{
	}

	public UnityWebRequest(string url, string method)
	{
	}

	public UnityWebRequest(Uri uri, string method)
	{
	}

	public UnityWebRequest(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler)
	{
	}

	public UnityWebRequest(Uri uri, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler)
	{
	}

	~UnityWebRequest()
	{
	}

	public void Dispose()
	{
	}

	private void DisposeHandlers()
	{
	}

	[NativeThrows]
	internal UnityWebRequestAsyncOperation BeginWebRequest()
	{
		return null;
	}

	public UnityWebRequestAsyncOperation SendWebRequest()
	{
		return null;
	}

	[NativeMethod(IsThreadSafe = true)]
	public void Abort()
	{
	}

	private UnityWebRequestError SetMethod(UnityWebRequestMethod methodType)
	{
		return UnityWebRequestError.OK;
	}

	internal void InternalSetMethod(UnityWebRequestMethod methodType)
	{
	}

	private UnityWebRequestError SetCustomMethod(string customMethodName)
	{
		return UnityWebRequestError.OK;
	}

	internal void InternalSetCustomMethod(string customMethodName)
	{
	}

	internal UnityWebRequestMethod GetMethod()
	{
		return UnityWebRequestMethod.Get;
	}

	internal string GetCustomMethod()
	{
		return null;
	}

	private UnityWebRequestError GetError()
	{
		return UnityWebRequestError.OK;
	}

	private string GetUrl()
	{
		return null;
	}

	private UnityWebRequestError SetUrl(string url)
	{
		return UnityWebRequestError.OK;
	}

	private void InternalSetUrl(string url)
	{
	}

	private float GetUploadProgress()
	{
		return 0f;
	}

	private bool IsExecuting()
	{
		return false;
	}

	[NativeThrows]
	private void SetRedirectLimitFromScripting(int limit)
	{
	}

	[NativeMethod("SetRequestHeader")]
	internal UnityWebRequestError InternalSetRequestHeader(string name, string value)
	{
		return UnityWebRequestError.OK;
	}

	public void SetRequestHeader(string name, string value)
	{
	}

	public string GetResponseHeader(string name)
	{
		return null;
	}

	internal string[] GetResponseHeaderKeys()
	{
		return null;
	}

	public Dictionary<string, string> GetResponseHeaders()
	{
		return null;
	}

	private UnityWebRequestError SetUploadHandler(UploadHandler uh)
	{
		return UnityWebRequestError.OK;
	}

	private UnityWebRequestError SetDownloadHandler(DownloadHandler dh)
	{
		return UnityWebRequestError.OK;
	}

	private UnityWebRequestError SetCertificateHandler(CertificateHandler ch)
	{
		return UnityWebRequestError.OK;
	}

	private UnityWebRequestError SetTimeoutMsec(int timeout)
	{
		return UnityWebRequestError.OK;
	}

	public static UnityWebRequest Get(string uri)
	{
		return null;
	}

	public static UnityWebRequest Get(Uri uri)
	{
		return null;
	}

	public static UnityWebRequest Delete(Uri uri)
	{
		return null;
	}

	public static UnityWebRequest Put(string uri, byte[] bodyData)
	{
		return null;
	}

	public static UnityWebRequest Post(string uri, WWWForm formData)
	{
		return null;
	}

	private static void SetupPost(UnityWebRequest request, WWWForm formData)
	{
	}

	public static string EscapeURL(string s)
	{
		return null;
	}

	public static string EscapeURL(string s, Encoding e)
	{
		return null;
	}
}
