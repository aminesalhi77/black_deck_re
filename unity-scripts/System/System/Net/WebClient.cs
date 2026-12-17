using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Cache;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net;

public class WebClient : Component
{
	private sealed class ProgressData
	{
		internal long BytesSent;

		internal long TotalBytesToSend;

		internal long BytesReceived;

		internal long TotalBytesToReceive;

		internal bool HasUploadPhase;

		internal void Reset()
		{
		}
	}

	private sealed class WebClientWriteStream : DelegatingStream
	{
		private readonly WebRequest _request;

		private readonly WebClient _webClient;

		public WebClientWriteStream(Stream stream, WebRequest request, WebClient webClient)
			: base(null)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetWebResponseTaskAsync_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<WebResponse> _003C_003Et__builder;

		public WebRequest request;

		public WebClient _003C_003E4__this;

		private WebRequest _003C_003E7__wrap1;

		private object _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDownloadBitsAsync_003Ed__150 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public WebClient _003C_003E4__this;

		public WebRequest request;

		public Stream writeStream;

		public AsyncOperation asyncOp;

		public Action<byte[], Exception, AsyncOperation> completionDelegate;

		private Exception _003Cexception_003E5__2;

		private byte[] _003CcopyBuffer_003E5__3;

		private ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private Stream _003C_003E7__wrap3;

		private Stream _003CreadStream_003E5__5;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__2;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUploadBitsAsync_003Ed__152 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public WebClient _003C_003E4__this;

		public WebRequest request;

		public byte[] header;

		public byte[] footer;

		public AsyncOperation asyncOp;

		public Stream readStream;

		public byte[] buffer;

		public int chunkSize;

		public Action<byte[], Exception, AsyncOperation> completionDelegate;

		private Exception _003Cexception_003E5__2;

		private Stream _003CwriteStream_003E5__3;

		private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__2;

		private Stream _003C_003E7__wrap3;

		private int _003CbytesRead_003E5__5;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__3;

		private int _003CtoWrite_003E5__6;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int DefaultCopyBufferLength = 8192;

	private const int DefaultDownloadBufferLength = 65536;

	private const string DefaultUploadFileContentType = "application/octet-stream";

	private const string UploadFileContentType = "multipart/form-data";

	private const string UploadValuesContentType = "application/x-www-form-urlencoded";

	private Uri _baseAddress;

	private ICredentials _credentials;

	private WebHeaderCollection _headers;

	private NameValueCollection _requestParameters;

	private WebResponse _webResponse;

	private WebRequest _webRequest;

	private Encoding _encoding;

	private string _method;

	private long _contentLength;

	private bool _initWebClientAsync;

	private bool _canceled;

	private ProgressData _progress;

	private IWebProxy _proxy;

	private bool _proxySet;

	private int _callNesting;

	private AsyncOperation _asyncOp;

	private SendOrPostCallback _downloadDataOperationCompleted;

	private SendOrPostCallback _openReadOperationCompleted;

	private SendOrPostCallback _openWriteOperationCompleted;

	private SendOrPostCallback _downloadStringOperationCompleted;

	private SendOrPostCallback _downloadFileOperationCompleted;

	private SendOrPostCallback _uploadStringOperationCompleted;

	private SendOrPostCallback _uploadDataOperationCompleted;

	private SendOrPostCallback _uploadFileOperationCompleted;

	private SendOrPostCallback _uploadValuesOperationCompleted;

	private SendOrPostCallback _reportDownloadProgressChanged;

	private SendOrPostCallback _reportUploadProgressChanged;

	[CompilerGenerated]
	private DownloadStringCompletedEventHandler m_DownloadStringCompleted;

	[CompilerGenerated]
	private DownloadDataCompletedEventHandler m_DownloadDataCompleted;

	[CompilerGenerated]
	private AsyncCompletedEventHandler m_DownloadFileCompleted;

	[CompilerGenerated]
	private UploadStringCompletedEventHandler m_UploadStringCompleted;

	[CompilerGenerated]
	private UploadDataCompletedEventHandler m_UploadDataCompleted;

	[CompilerGenerated]
	private UploadFileCompletedEventHandler m_UploadFileCompleted;

	[CompilerGenerated]
	private UploadValuesCompletedEventHandler m_UploadValuesCompleted;

	[CompilerGenerated]
	private OpenReadCompletedEventHandler m_OpenReadCompleted;

	[CompilerGenerated]
	private OpenWriteCompletedEventHandler m_OpenWriteCompleted;

	[CompilerGenerated]
	private DownloadProgressChangedEventHandler m_DownloadProgressChanged;

	[CompilerGenerated]
	private UploadProgressChangedEventHandler m_UploadProgressChanged;

	private static readonly char[] s_parseContentTypeSeparators;

	private static readonly Encoding[] s_knownEncodings;

	public Encoding Encoding
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string BaseAddress
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ICredentials Credentials
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool UseDefaultCredentials
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public WebHeaderCollection Headers
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public NameValueCollection QueryString
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public WebHeaderCollection ResponseHeaders => null;

	public IWebProxy Proxy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RequestCachePolicy CachePolicy { get; set; }

	public bool IsBusy => false;

	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool AllowReadStreamBuffering { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
	public bool AllowWriteStreamBuffering { get; set; }

	public event DownloadStringCompletedEventHandler DownloadStringCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event DownloadDataCompletedEventHandler DownloadDataCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event AsyncCompletedEventHandler DownloadFileCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event UploadStringCompletedEventHandler UploadStringCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event UploadDataCompletedEventHandler UploadDataCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event UploadFileCompletedEventHandler UploadFileCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event UploadValuesCompletedEventHandler UploadValuesCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event OpenReadCompletedEventHandler OpenReadCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event OpenWriteCompletedEventHandler OpenWriteCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event DownloadProgressChangedEventHandler DownloadProgressChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event UploadProgressChangedEventHandler UploadProgressChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
	public event WriteStreamClosedEventHandler WriteStreamClosed
	{
		add
		{
		}
		remove
		{
		}
	}

	protected virtual void OnDownloadStringCompleted(DownloadStringCompletedEventArgs e)
	{
	}

	protected virtual void OnDownloadDataCompleted(DownloadDataCompletedEventArgs e)
	{
	}

	protected virtual void OnDownloadFileCompleted(AsyncCompletedEventArgs e)
	{
	}

	protected virtual void OnDownloadProgressChanged(DownloadProgressChangedEventArgs e)
	{
	}

	protected virtual void OnUploadStringCompleted(UploadStringCompletedEventArgs e)
	{
	}

	protected virtual void OnUploadDataCompleted(UploadDataCompletedEventArgs e)
	{
	}

	protected virtual void OnUploadFileCompleted(UploadFileCompletedEventArgs e)
	{
	}

	protected virtual void OnUploadValuesCompleted(UploadValuesCompletedEventArgs e)
	{
	}

	protected virtual void OnUploadProgressChanged(UploadProgressChangedEventArgs e)
	{
	}

	protected virtual void OnOpenReadCompleted(OpenReadCompletedEventArgs e)
	{
	}

	protected virtual void OnOpenWriteCompleted(OpenWriteCompletedEventArgs e)
	{
	}

	private void StartOperation()
	{
	}

	private AsyncOperation StartAsyncOperation(object userToken)
	{
		return null;
	}

	private void EndOperation()
	{
	}

	protected virtual WebRequest GetWebRequest(Uri address)
	{
		return null;
	}

	protected virtual WebResponse GetWebResponse(WebRequest request)
	{
		return null;
	}

	protected virtual WebResponse GetWebResponse(WebRequest request, IAsyncResult result)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetWebResponseTaskAsync_003Ed__112))]
	private Task<WebResponse> GetWebResponseTaskAsync(WebRequest request)
	{
		return null;
	}

	public byte[] DownloadData(string address)
	{
		return null;
	}

	public byte[] DownloadData(Uri address)
	{
		return null;
	}

	private byte[] DownloadDataInternal(Uri address, out WebRequest request)
	{
		request = null;
		return null;
	}

	public void DownloadFile(string address, string fileName)
	{
	}

	public void DownloadFile(Uri address, string fileName)
	{
	}

	public Stream OpenRead(string address)
	{
		return null;
	}

	public Stream OpenRead(Uri address)
	{
		return null;
	}

	public Stream OpenWrite(string address)
	{
		return null;
	}

	public Stream OpenWrite(Uri address)
	{
		return null;
	}

	public Stream OpenWrite(string address, string method)
	{
		return null;
	}

	public Stream OpenWrite(Uri address, string method)
	{
		return null;
	}

	public byte[] UploadData(string address, byte[] data)
	{
		return null;
	}

	public byte[] UploadData(Uri address, byte[] data)
	{
		return null;
	}

	public byte[] UploadData(string address, string method, byte[] data)
	{
		return null;
	}

	public byte[] UploadData(Uri address, string method, byte[] data)
	{
		return null;
	}

	private byte[] UploadDataInternal(Uri address, string method, byte[] data, out WebRequest request)
	{
		request = null;
		return null;
	}

	private void OpenFileInternal(bool needsHeaderAndBoundary, string fileName, ref FileStream fs, ref byte[] buffer, ref byte[] formHeaderBytes, ref byte[] boundaryBytes)
	{
	}

	public byte[] UploadFile(string address, string fileName)
	{
		return null;
	}

	public byte[] UploadFile(Uri address, string fileName)
	{
		return null;
	}

	public byte[] UploadFile(string address, string method, string fileName)
	{
		return null;
	}

	public byte[] UploadFile(Uri address, string method, string fileName)
	{
		return null;
	}

	private byte[] GetValuesToUpload(NameValueCollection data)
	{
		return null;
	}

	public byte[] UploadValues(string address, NameValueCollection data)
	{
		return null;
	}

	public byte[] UploadValues(Uri address, NameValueCollection data)
	{
		return null;
	}

	public byte[] UploadValues(string address, string method, NameValueCollection data)
	{
		return null;
	}

	public byte[] UploadValues(Uri address, string method, NameValueCollection data)
	{
		return null;
	}

	public string UploadString(string address, string data)
	{
		return null;
	}

	public string UploadString(Uri address, string data)
	{
		return null;
	}

	public string UploadString(string address, string method, string data)
	{
		return null;
	}

	public string UploadString(Uri address, string method, string data)
	{
		return null;
	}

	public string DownloadString(string address)
	{
		return null;
	}

	public string DownloadString(Uri address)
	{
		return null;
	}

	private static void AbortRequest(WebRequest request)
	{
	}

	private void CopyHeadersTo(WebRequest request)
	{
	}

	private Uri GetUri(string address)
	{
		return null;
	}

	private Uri GetUri(Uri address)
	{
		return null;
	}

	private byte[] DownloadBits(WebRequest request, Stream writeStream)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDownloadBitsAsync_003Ed__150))]
	private void DownloadBitsAsync(WebRequest request, Stream writeStream, AsyncOperation asyncOp, Action<byte[], Exception, AsyncOperation> completionDelegate)
	{
	}

	private byte[] UploadBits(WebRequest request, Stream readStream, byte[] buffer, int chunkSize, byte[] header, byte[] footer)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUploadBitsAsync_003Ed__152))]
	private void UploadBitsAsync(WebRequest request, Stream readStream, byte[] buffer, int chunkSize, byte[] header, byte[] footer, AsyncOperation asyncOp, Action<byte[], Exception, AsyncOperation> completionDelegate)
	{
	}

	private static bool ByteArrayHasPrefix(byte[] prefix, byte[] byteArray)
	{
		return false;
	}

	private string GetStringUsingEncoding(WebRequest request, byte[] data)
	{
		return null;
	}

	private string MapToDefaultMethod(Uri address)
	{
		return null;
	}

	private static string UrlEncode(string str)
	{
		return null;
	}

	private static byte[] UrlEncodeBytesToBytesInternal(byte[] bytes, int offset, int count, bool alwaysCreateReturnValue)
	{
		return null;
	}

	private static char IntToHex(int n)
	{
		return '\0';
	}

	private static bool IsSafe(char ch)
	{
		return false;
	}

	private void InvokeOperationCompleted(AsyncOperation asyncOp, SendOrPostCallback callback, AsyncCompletedEventArgs eventArgs)
	{
	}

	public void OpenReadAsync(Uri address)
	{
	}

	public void OpenReadAsync(Uri address, object userToken)
	{
	}

	public void OpenWriteAsync(Uri address)
	{
	}

	public void OpenWriteAsync(Uri address, string method)
	{
	}

	public void OpenWriteAsync(Uri address, string method, object userToken)
	{
	}

	private void DownloadStringAsyncCallback(byte[] returnBytes, Exception exception, object state)
	{
	}

	public void DownloadStringAsync(Uri address)
	{
	}

	public void DownloadStringAsync(Uri address, object userToken)
	{
	}

	private void DownloadDataAsyncCallback(byte[] returnBytes, Exception exception, object state)
	{
	}

	public void DownloadDataAsync(Uri address)
	{
	}

	public void DownloadDataAsync(Uri address, object userToken)
	{
	}

	private void DownloadFileAsyncCallback(byte[] returnBytes, Exception exception, object state)
	{
	}

	public void DownloadFileAsync(Uri address, string fileName)
	{
	}

	public void DownloadFileAsync(Uri address, string fileName, object userToken)
	{
	}

	public void UploadStringAsync(Uri address, string data)
	{
	}

	public void UploadStringAsync(Uri address, string method, string data)
	{
	}

	public void UploadStringAsync(Uri address, string method, string data, object userToken)
	{
	}

	public void UploadDataAsync(Uri address, byte[] data)
	{
	}

	public void UploadDataAsync(Uri address, string method, byte[] data)
	{
	}

	public void UploadDataAsync(Uri address, string method, byte[] data, object userToken)
	{
	}

	public void UploadFileAsync(Uri address, string fileName)
	{
	}

	public void UploadFileAsync(Uri address, string method, string fileName)
	{
	}

	public void UploadFileAsync(Uri address, string method, string fileName, object userToken)
	{
	}

	public void UploadValuesAsync(Uri address, NameValueCollection data)
	{
	}

	public void UploadValuesAsync(Uri address, string method, NameValueCollection data)
	{
	}

	public void UploadValuesAsync(Uri address, string method, NameValueCollection data, object userToken)
	{
	}

	private static Exception GetExceptionToPropagate(Exception e)
	{
		return null;
	}

	public void CancelAsync()
	{
	}

	public Task<string> DownloadStringTaskAsync(string address)
	{
		return null;
	}

	public Task<string> DownloadStringTaskAsync(Uri address)
	{
		return null;
	}

	public Task<Stream> OpenReadTaskAsync(string address)
	{
		return null;
	}

	public Task<Stream> OpenReadTaskAsync(Uri address)
	{
		return null;
	}

	public Task<Stream> OpenWriteTaskAsync(string address)
	{
		return null;
	}

	public Task<Stream> OpenWriteTaskAsync(Uri address)
	{
		return null;
	}

	public Task<Stream> OpenWriteTaskAsync(string address, string method)
	{
		return null;
	}

	public Task<Stream> OpenWriteTaskAsync(Uri address, string method)
	{
		return null;
	}

	public Task<string> UploadStringTaskAsync(string address, string data)
	{
		return null;
	}

	public Task<string> UploadStringTaskAsync(Uri address, string data)
	{
		return null;
	}

	public Task<string> UploadStringTaskAsync(string address, string method, string data)
	{
		return null;
	}

	public Task<string> UploadStringTaskAsync(Uri address, string method, string data)
	{
		return null;
	}

	public Task<byte[]> DownloadDataTaskAsync(string address)
	{
		return null;
	}

	public Task<byte[]> DownloadDataTaskAsync(Uri address)
	{
		return null;
	}

	public Task DownloadFileTaskAsync(string address, string fileName)
	{
		return null;
	}

	public Task DownloadFileTaskAsync(Uri address, string fileName)
	{
		return null;
	}

	public Task<byte[]> UploadDataTaskAsync(string address, byte[] data)
	{
		return null;
	}

	public Task<byte[]> UploadDataTaskAsync(Uri address, byte[] data)
	{
		return null;
	}

	public Task<byte[]> UploadDataTaskAsync(string address, string method, byte[] data)
	{
		return null;
	}

	public Task<byte[]> UploadDataTaskAsync(Uri address, string method, byte[] data)
	{
		return null;
	}

	public Task<byte[]> UploadFileTaskAsync(string address, string fileName)
	{
		return null;
	}

	public Task<byte[]> UploadFileTaskAsync(Uri address, string fileName)
	{
		return null;
	}

	public Task<byte[]> UploadFileTaskAsync(string address, string method, string fileName)
	{
		return null;
	}

	public Task<byte[]> UploadFileTaskAsync(Uri address, string method, string fileName)
	{
		return null;
	}

	public Task<byte[]> UploadValuesTaskAsync(string address, NameValueCollection data)
	{
		return null;
	}

	public Task<byte[]> UploadValuesTaskAsync(string address, string method, NameValueCollection data)
	{
		return null;
	}

	public Task<byte[]> UploadValuesTaskAsync(Uri address, NameValueCollection data)
	{
		return null;
	}

	public Task<byte[]> UploadValuesTaskAsync(Uri address, string method, NameValueCollection data)
	{
		return null;
	}

	private void HandleCompletion<TAsyncCompletedEventArgs, TCompletionDelegate, T>(TaskCompletionSource<T> tcs, TAsyncCompletedEventArgs e, Func<TAsyncCompletedEventArgs, T> getResult, TCompletionDelegate handler, Action<WebClient, TCompletionDelegate> unregisterHandler) where TAsyncCompletedEventArgs : AsyncCompletedEventArgs
	{
	}

	private void PostProgressChanged(AsyncOperation asyncOp, ProgressData progress)
	{
	}

	private static void ThrowIfNull(object argument, string parameterName)
	{
	}

	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	protected virtual void OnWriteStreamClosed(WriteStreamClosedEventArgs e)
	{
	}
}
