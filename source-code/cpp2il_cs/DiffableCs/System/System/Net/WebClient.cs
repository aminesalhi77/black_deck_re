namespace System.Net;

public class WebClient : Component
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DownloadStringCompletedEventArgs, String> <>9__192_1; //Field offset: 0x8
		public static Action<WebClient, DownloadStringCompletedEventHandler> <>9__192_2; //Field offset: 0x10
		public static Func<OpenReadCompletedEventArgs, Stream> <>9__194_1; //Field offset: 0x18
		public static Action<WebClient, OpenReadCompletedEventHandler> <>9__194_2; //Field offset: 0x20
		public static Func<OpenWriteCompletedEventArgs, Stream> <>9__198_1; //Field offset: 0x28
		public static Action<WebClient, OpenWriteCompletedEventHandler> <>9__198_2; //Field offset: 0x30
		public static Func<UploadStringCompletedEventArgs, String> <>9__202_1; //Field offset: 0x38
		public static Action<WebClient, UploadStringCompletedEventHandler> <>9__202_2; //Field offset: 0x40
		public static Func<DownloadDataCompletedEventArgs, Byte[]> <>9__204_1; //Field offset: 0x48
		public static Action<WebClient, DownloadDataCompletedEventHandler> <>9__204_2; //Field offset: 0x50
		public static Func<AsyncCompletedEventArgs, Object> <>9__206_1; //Field offset: 0x58
		public static Action<WebClient, AsyncCompletedEventHandler> <>9__206_2; //Field offset: 0x60
		public static Func<UploadDataCompletedEventArgs, Byte[]> <>9__210_1; //Field offset: 0x68
		public static Action<WebClient, UploadDataCompletedEventHandler> <>9__210_2; //Field offset: 0x70
		public static Func<UploadFileCompletedEventArgs, Byte[]> <>9__214_1; //Field offset: 0x78
		public static Action<WebClient, UploadFileCompletedEventHandler> <>9__214_2; //Field offset: 0x80
		public static Func<UploadValuesCompletedEventArgs, Byte[]> <>9__218_1; //Field offset: 0x88
		public static Action<WebClient, UploadValuesCompletedEventHandler> <>9__218_2; //Field offset: 0x90

		private static <>c() { }

		public <>c() { }

		internal Byte[] <DownloadDataTaskAsync>b__204_1(DownloadDataCompletedEventArgs args) { }

		internal void <DownloadDataTaskAsync>b__204_2(WebClient webClient, DownloadDataCompletedEventHandler completion) { }

		internal object <DownloadFileTaskAsync>b__206_1(AsyncCompletedEventArgs args) { }

		internal void <DownloadFileTaskAsync>b__206_2(WebClient webClient, AsyncCompletedEventHandler completion) { }

		internal string <DownloadStringTaskAsync>b__192_1(DownloadStringCompletedEventArgs args) { }

		internal void <DownloadStringTaskAsync>b__192_2(WebClient webClient, DownloadStringCompletedEventHandler completion) { }

		internal Stream <OpenReadTaskAsync>b__194_1(OpenReadCompletedEventArgs args) { }

		internal void <OpenReadTaskAsync>b__194_2(WebClient webClient, OpenReadCompletedEventHandler completion) { }

		internal Stream <OpenWriteTaskAsync>b__198_1(OpenWriteCompletedEventArgs args) { }

		internal void <OpenWriteTaskAsync>b__198_2(WebClient webClient, OpenWriteCompletedEventHandler completion) { }

		internal Byte[] <UploadDataTaskAsync>b__210_1(UploadDataCompletedEventArgs args) { }

		internal void <UploadDataTaskAsync>b__210_2(WebClient webClient, UploadDataCompletedEventHandler completion) { }

		internal Byte[] <UploadFileTaskAsync>b__214_1(UploadFileCompletedEventArgs args) { }

		internal void <UploadFileTaskAsync>b__214_2(WebClient webClient, UploadFileCompletedEventHandler completion) { }

		internal string <UploadStringTaskAsync>b__202_1(UploadStringCompletedEventArgs args) { }

		internal void <UploadStringTaskAsync>b__202_2(WebClient webClient, UploadStringCompletedEventHandler completion) { }

		internal Byte[] <UploadValuesTaskAsync>b__218_1(UploadValuesCompletedEventArgs args) { }

		internal void <UploadValuesTaskAsync>b__218_2(WebClient webClient, UploadValuesCompletedEventHandler completion) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass164_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public AsyncOperation asyncOp; //Field offset: 0x18
		public WebRequest request; //Field offset: 0x20

		public <>c__DisplayClass164_0() { }

		internal void <OpenReadAsync>b__0(IAsyncResult iar) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass167_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public AsyncOperation asyncOp; //Field offset: 0x18
		public WebRequest request; //Field offset: 0x20

		public <>c__DisplayClass167_0() { }

		internal void <OpenWriteAsync>b__0(IAsyncResult iar) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass182_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public AsyncOperation asyncOp; //Field offset: 0x18

		public <>c__DisplayClass182_0() { }

		internal void <UploadDataAsync>b__0(Byte[] result, Exception error, AsyncOperation uploadAsyncOp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass185_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public AsyncOperation asyncOp; //Field offset: 0x18

		public <>c__DisplayClass185_0() { }

		internal void <UploadFileAsync>b__0(Byte[] result, Exception error, AsyncOperation uploadAsyncOp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass188_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public AsyncOperation asyncOp; //Field offset: 0x18

		public <>c__DisplayClass188_0() { }

		internal void <UploadValuesAsync>b__0(Byte[] result, Exception error, AsyncOperation uploadAsyncOp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass192_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<String> tcs; //Field offset: 0x18
		public DownloadStringCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass192_0() { }

		internal void <DownloadStringTaskAsync>b__0(object sender, DownloadStringCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass194_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<Stream> tcs; //Field offset: 0x18
		public OpenReadCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass194_0() { }

		internal void <OpenReadTaskAsync>b__0(object sender, OpenReadCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass198_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<Stream> tcs; //Field offset: 0x18
		public OpenWriteCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass198_0() { }

		internal void <OpenWriteTaskAsync>b__0(object sender, OpenWriteCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass202_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<String> tcs; //Field offset: 0x18
		public UploadStringCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass202_0() { }

		internal void <UploadStringTaskAsync>b__0(object sender, UploadStringCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass204_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<Byte[]> tcs; //Field offset: 0x18
		public DownloadDataCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass204_0() { }

		internal void <DownloadDataTaskAsync>b__0(object sender, DownloadDataCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass206_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<Object> tcs; //Field offset: 0x18
		public AsyncCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass206_0() { }

		internal void <DownloadFileTaskAsync>b__0(object sender, AsyncCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass210_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<Byte[]> tcs; //Field offset: 0x18
		public UploadDataCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass210_0() { }

		internal void <UploadDataTaskAsync>b__0(object sender, UploadDataCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass214_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<Byte[]> tcs; //Field offset: 0x18
		public UploadFileCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass214_0() { }

		internal void <UploadFileTaskAsync>b__0(object sender, UploadFileCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass218_0
	{
		public WebClient <>4__this; //Field offset: 0x10
		public TaskCompletionSource<Byte[]> tcs; //Field offset: 0x18
		public UploadValuesCompletedEventHandler handler; //Field offset: 0x20

		public <>c__DisplayClass218_0() { }

		internal void <UploadValuesTaskAsync>b__0(object sender, UploadValuesCompletedEventArgs e) { }

	}

	[CompilerGenerated]
	private struct <DownloadBitsAsync>d__150 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public WebClient <>4__this; //Field offset: 0x28
		public WebRequest request; //Field offset: 0x30
		public Stream writeStream; //Field offset: 0x38
		public AsyncOperation asyncOp; //Field offset: 0x40
		public Action<Byte[], Exception, AsyncOperation> completionDelegate; //Field offset: 0x48
		private Exception <exception>5__2; //Field offset: 0x50
		private Byte[] <copyBuffer>5__3; //Field offset: 0x58
		private ConfiguredTaskAwaiter<WebResponse> <>u__1; //Field offset: 0x60
		private Stream <>7__wrap3; //Field offset: 0x70
		private Stream <readStream>5__5; //Field offset: 0x78
		private ConfiguredValueTaskAwaiter<Int32> <>u__2; //Field offset: 0x80
		private ConfiguredValueTaskAwaiter <>u__3; //Field offset: 0x90

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetWebResponseTaskAsync>d__112 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<WebResponse> <>t__builder; //Field offset: 0x8
		public WebRequest request; //Field offset: 0x20
		public WebClient <>4__this; //Field offset: 0x28
		private WebRequest <>7__wrap1; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UploadBitsAsync>d__152 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public WebClient <>4__this; //Field offset: 0x28
		public WebRequest request; //Field offset: 0x30
		public Byte[] header; //Field offset: 0x38
		public Byte[] footer; //Field offset: 0x40
		public AsyncOperation asyncOp; //Field offset: 0x48
		public Stream readStream; //Field offset: 0x50
		public Byte[] buffer; //Field offset: 0x58
		public int chunkSize; //Field offset: 0x60
		public Action<Byte[], Exception, AsyncOperation> completionDelegate; //Field offset: 0x68
		private Exception <exception>5__2; //Field offset: 0x70
		private Stream <writeStream>5__3; //Field offset: 0x78
		private ConfiguredTaskAwaiter<Stream> <>u__1; //Field offset: 0x80
		private ConfiguredValueTaskAwaiter <>u__2; //Field offset: 0x90
		private Stream <>7__wrap3; //Field offset: 0xA0
		private int <bytesRead>5__5; //Field offset: 0xA8
		private ConfiguredValueTaskAwaiter<Int32> <>u__3; //Field offset: 0xB0
		private int <toWrite>5__6; //Field offset: 0xC0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class ProgressData
	{
		internal long BytesSent; //Field offset: 0x10
		internal long TotalBytesToSend; //Field offset: 0x18
		internal long BytesReceived; //Field offset: 0x20
		internal long TotalBytesToReceive; //Field offset: 0x28
		internal bool HasUploadPhase; //Field offset: 0x30

		public ProgressData() { }

		internal void Reset() { }

	}

	private sealed class WebClientWriteStream : DelegatingStream
	{
		private readonly WebRequest _request; //Field offset: 0x30
		private readonly WebClient _webClient; //Field offset: 0x38

		public WebClientWriteStream(Stream stream, WebRequest request, WebClient webClient) { }

		protected virtual void Dispose(bool disposing) { }

	}

	private const int DefaultCopyBufferLength = 8192; //Field offset: 0x0
	private const string UploadValuesContentType = "application/x-www-form-urlencoded"; //Field offset: 0x0
	private const string UploadFileContentType = "multipart/form-data"; //Field offset: 0x0
	private static readonly Char[] s_parseContentTypeSeparators; //Field offset: 0x0
	private const int DefaultDownloadBufferLength = 65536; //Field offset: 0x0
	private const string DefaultUploadFileContentType = "application/octet-stream"; //Field offset: 0x0
	private static readonly Encoding[] s_knownEncodings; //Field offset: 0x8
	private Uri _baseAddress; //Field offset: 0x28
	private ICredentials _credentials; //Field offset: 0x30
	private WebHeaderCollection _headers; //Field offset: 0x38
	private NameValueCollection _requestParameters; //Field offset: 0x40
	private WebResponse _webResponse; //Field offset: 0x48
	private WebRequest _webRequest; //Field offset: 0x50
	private Encoding _encoding; //Field offset: 0x58
	private string _method; //Field offset: 0x60
	private long _contentLength; //Field offset: 0x68
	private bool _initWebClientAsync; //Field offset: 0x70
	private bool _canceled; //Field offset: 0x71
	private ProgressData _progress; //Field offset: 0x78
	private IWebProxy _proxy; //Field offset: 0x80
	private bool _proxySet; //Field offset: 0x88
	private int _callNesting; //Field offset: 0x8C
	private AsyncOperation _asyncOp; //Field offset: 0x90
	private SendOrPostCallback _downloadDataOperationCompleted; //Field offset: 0x98
	private SendOrPostCallback _openReadOperationCompleted; //Field offset: 0xA0
	private SendOrPostCallback _openWriteOperationCompleted; //Field offset: 0xA8
	private SendOrPostCallback _downloadStringOperationCompleted; //Field offset: 0xB0
	private SendOrPostCallback _downloadFileOperationCompleted; //Field offset: 0xB8
	private SendOrPostCallback _uploadStringOperationCompleted; //Field offset: 0xC0
	private SendOrPostCallback _uploadDataOperationCompleted; //Field offset: 0xC8
	private SendOrPostCallback _uploadFileOperationCompleted; //Field offset: 0xD0
	private SendOrPostCallback _uploadValuesOperationCompleted; //Field offset: 0xD8
	private SendOrPostCallback _reportDownloadProgressChanged; //Field offset: 0xE0
	private SendOrPostCallback _reportUploadProgressChanged; //Field offset: 0xE8
	[CompilerGenerated]
	private DownloadStringCompletedEventHandler DownloadStringCompleted; //Field offset: 0xF0
	[CompilerGenerated]
	private DownloadDataCompletedEventHandler DownloadDataCompleted; //Field offset: 0xF8
	[CompilerGenerated]
	private AsyncCompletedEventHandler DownloadFileCompleted; //Field offset: 0x100
	[CompilerGenerated]
	private UploadStringCompletedEventHandler UploadStringCompleted; //Field offset: 0x108
	[CompilerGenerated]
	private UploadDataCompletedEventHandler UploadDataCompleted; //Field offset: 0x110
	[CompilerGenerated]
	private UploadFileCompletedEventHandler UploadFileCompleted; //Field offset: 0x118
	[CompilerGenerated]
	private UploadValuesCompletedEventHandler UploadValuesCompleted; //Field offset: 0x120
	[CompilerGenerated]
	private OpenReadCompletedEventHandler OpenReadCompleted; //Field offset: 0x128
	[CompilerGenerated]
	private OpenWriteCompletedEventHandler OpenWriteCompleted; //Field offset: 0x130
	[CompilerGenerated]
	private DownloadProgressChangedEventHandler DownloadProgressChanged; //Field offset: 0x138
	[CompilerGenerated]
	private UploadProgressChangedEventHandler UploadProgressChanged; //Field offset: 0x140
	[CompilerGenerated]
	private RequestCachePolicy <CachePolicy>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private bool <AllowReadStreamBuffering>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private bool <AllowWriteStreamBuffering>k__BackingField; //Field offset: 0x151

	public event DownloadDataCompletedEventHandler DownloadDataCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event AsyncCompletedEventHandler DownloadFileCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event DownloadProgressChangedEventHandler DownloadProgressChanged
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event DownloadStringCompletedEventHandler DownloadStringCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event OpenReadCompletedEventHandler OpenReadCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event OpenWriteCompletedEventHandler OpenWriteCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event UploadDataCompletedEventHandler UploadDataCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event UploadFileCompletedEventHandler UploadFileCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event UploadProgressChangedEventHandler UploadProgressChanged
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event UploadStringCompletedEventHandler UploadStringCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event UploadValuesCompletedEventHandler UploadValuesCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public event WriteStreamClosedEventHandler WriteStreamClosed
	{
		 add { } //Length: 4
		 remove { } //Length: 4
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public bool AllowReadStreamBuffering
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	public bool AllowWriteStreamBuffering
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public string BaseAddress
	{
		 get { } //Length: 168
		 set { } //Length: 356
	}

	public RequestCachePolicy CachePolicy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public ICredentials Credentials
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Encoding Encoding
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public WebHeaderCollection Headers
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	public bool IsBusy
	{
		 get { } //Length: 16
	}

	public IWebProxy Proxy
	{
		 get { } //Length: 108
		 set { } //Length: 36
	}

	public NameValueCollection QueryString
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	public WebHeaderCollection ResponseHeaders
	{
		 get { } //Length: 28
	}

	public bool UseDefaultCredentials
	{
		 get { } //Length: 100
		 set { } //Length: 120
	}

	private static WebClient() { }

	public WebClient() { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_0(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_1(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_10(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_2(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_3(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_4(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_5(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_6(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_7(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_8(object arg) { }

	[CompilerGenerated]
	private void <StartAsyncOperation>b__78_9(object arg) { }

	[CompilerGenerated]
	private void <UploadStringAsync>b__179_0(Byte[] bytesResult, Exception error, AsyncOperation uploadAsyncOp) { }

	private static void AbortRequest(WebRequest request) { }

	[CompilerGenerated]
	public void add_DownloadDataCompleted(DownloadDataCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_DownloadFileCompleted(AsyncCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_DownloadProgressChanged(DownloadProgressChangedEventHandler value) { }

	[CompilerGenerated]
	public void add_DownloadStringCompleted(DownloadStringCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_OpenReadCompleted(OpenReadCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_OpenWriteCompleted(OpenWriteCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_UploadDataCompleted(UploadDataCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_UploadFileCompleted(UploadFileCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_UploadProgressChanged(UploadProgressChangedEventHandler value) { }

	[CompilerGenerated]
	public void add_UploadStringCompleted(UploadStringCompletedEventHandler value) { }

	[CompilerGenerated]
	public void add_UploadValuesCompleted(UploadValuesCompletedEventHandler value) { }

	public void add_WriteStreamClosed(WriteStreamClosedEventHandler value) { }

	private static bool ByteArrayHasPrefix(Byte[] prefix, Byte[] byteArray) { }

	public void CancelAsync() { }

	private void CopyHeadersTo(WebRequest request) { }

	private Byte[] DownloadBits(WebRequest request, Stream writeStream) { }

	[AsyncStateMachine(typeof(<DownloadBitsAsync>d__150))]
	private void DownloadBitsAsync(WebRequest request, Stream writeStream, AsyncOperation asyncOp, Action<Byte[], Exception, AsyncOperation> completionDelegate) { }

	public Byte[] DownloadData(Uri address) { }

	public Byte[] DownloadData(string address) { }

	public void DownloadDataAsync(Uri address) { }

	public void DownloadDataAsync(Uri address, object userToken) { }

	private void DownloadDataAsyncCallback(Byte[] returnBytes, Exception exception, object state) { }

	private Byte[] DownloadDataInternal(Uri address, out WebRequest request) { }

	public Task<Byte[]> DownloadDataTaskAsync(string address) { }

	public Task<Byte[]> DownloadDataTaskAsync(Uri address) { }

	public void DownloadFile(string address, string fileName) { }

	public void DownloadFile(Uri address, string fileName) { }

	public void DownloadFileAsync(Uri address, string fileName) { }

	public void DownloadFileAsync(Uri address, string fileName, object userToken) { }

	private void DownloadFileAsyncCallback(Byte[] returnBytes, Exception exception, object state) { }

	public Task DownloadFileTaskAsync(Uri address, string fileName) { }

	public Task DownloadFileTaskAsync(string address, string fileName) { }

	public string DownloadString(string address) { }

	public string DownloadString(Uri address) { }

	public void DownloadStringAsync(Uri address) { }

	public void DownloadStringAsync(Uri address, object userToken) { }

	private void DownloadStringAsyncCallback(Byte[] returnBytes, Exception exception, object state) { }

	public Task<String> DownloadStringTaskAsync(string address) { }

	public Task<String> DownloadStringTaskAsync(Uri address) { }

	private void EndOperation() { }

	[CompilerGenerated]
	public bool get_AllowReadStreamBuffering() { }

	[CompilerGenerated]
	public bool get_AllowWriteStreamBuffering() { }

	public string get_BaseAddress() { }

	[CompilerGenerated]
	public RequestCachePolicy get_CachePolicy() { }

	public ICredentials get_Credentials() { }

	public Encoding get_Encoding() { }

	public WebHeaderCollection get_Headers() { }

	public bool get_IsBusy() { }

	public IWebProxy get_Proxy() { }

	public NameValueCollection get_QueryString() { }

	public WebHeaderCollection get_ResponseHeaders() { }

	public bool get_UseDefaultCredentials() { }

	private static Exception GetExceptionToPropagate(Exception e) { }

	private string GetStringUsingEncoding(WebRequest request, Byte[] data) { }

	private Uri GetUri(Uri address) { }

	private Uri GetUri(string address) { }

	private Byte[] GetValuesToUpload(NameValueCollection data) { }

	protected override WebRequest GetWebRequest(Uri address) { }

	protected override WebResponse GetWebResponse(WebRequest request, IAsyncResult result) { }

	protected override WebResponse GetWebResponse(WebRequest request) { }

	[AsyncStateMachine(typeof(<GetWebResponseTaskAsync>d__112))]
	private Task<WebResponse> GetWebResponseTaskAsync(WebRequest request) { }

	private void HandleCompletion(TaskCompletionSource<T> tcs, TAsyncCompletedEventArgs e, Func<TAsyncCompletedEventArgs, T> getResult, TCompletionDelegate handler, Action<WebClient, TCompletionDelegate> unregisterHandler) { }

	private static char IntToHex(int n) { }

	private void InvokeOperationCompleted(AsyncOperation asyncOp, SendOrPostCallback callback, AsyncCompletedEventArgs eventArgs) { }

	private static bool IsSafe(char ch) { }

	private string MapToDefaultMethod(Uri address) { }

	protected override void OnDownloadDataCompleted(DownloadDataCompletedEventArgs e) { }

	protected override void OnDownloadFileCompleted(AsyncCompletedEventArgs e) { }

	protected override void OnDownloadProgressChanged(DownloadProgressChangedEventArgs e) { }

	protected override void OnDownloadStringCompleted(DownloadStringCompletedEventArgs e) { }

	protected override void OnOpenReadCompleted(OpenReadCompletedEventArgs e) { }

	protected override void OnOpenWriteCompleted(OpenWriteCompletedEventArgs e) { }

	protected override void OnUploadDataCompleted(UploadDataCompletedEventArgs e) { }

	protected override void OnUploadFileCompleted(UploadFileCompletedEventArgs e) { }

	protected override void OnUploadProgressChanged(UploadProgressChangedEventArgs e) { }

	protected override void OnUploadStringCompleted(UploadStringCompletedEventArgs e) { }

	protected override void OnUploadValuesCompleted(UploadValuesCompletedEventArgs e) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	protected override void OnWriteStreamClosed(WriteStreamClosedEventArgs e) { }

	private void OpenFileInternal(bool needsHeaderAndBoundary, string fileName, ref FileStream fs, ref Byte[] buffer, ref Byte[] formHeaderBytes, ref Byte[] boundaryBytes) { }

	public Stream OpenRead(Uri address) { }

	public Stream OpenRead(string address) { }

	public void OpenReadAsync(Uri address, object userToken) { }

	public void OpenReadAsync(Uri address) { }

	public Task<Stream> OpenReadTaskAsync(string address) { }

	public Task<Stream> OpenReadTaskAsync(Uri address) { }

	public Stream OpenWrite(Uri address, string method) { }

	public Stream OpenWrite(Uri address) { }

	public Stream OpenWrite(string address) { }

	public Stream OpenWrite(string address, string method) { }

	public void OpenWriteAsync(Uri address, string method, object userToken) { }

	public void OpenWriteAsync(Uri address, string method) { }

	public void OpenWriteAsync(Uri address) { }

	public Task<Stream> OpenWriteTaskAsync(Uri address, string method) { }

	public Task<Stream> OpenWriteTaskAsync(Uri address) { }

	public Task<Stream> OpenWriteTaskAsync(string address) { }

	public Task<Stream> OpenWriteTaskAsync(string address, string method) { }

	private void PostProgressChanged(AsyncOperation asyncOp, ProgressData progress) { }

	[CompilerGenerated]
	public void remove_DownloadDataCompleted(DownloadDataCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_DownloadFileCompleted(AsyncCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_DownloadProgressChanged(DownloadProgressChangedEventHandler value) { }

	[CompilerGenerated]
	public void remove_DownloadStringCompleted(DownloadStringCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_OpenReadCompleted(OpenReadCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_OpenWriteCompleted(OpenWriteCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_UploadDataCompleted(UploadDataCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_UploadFileCompleted(UploadFileCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_UploadProgressChanged(UploadProgressChangedEventHandler value) { }

	[CompilerGenerated]
	public void remove_UploadStringCompleted(UploadStringCompletedEventHandler value) { }

	[CompilerGenerated]
	public void remove_UploadValuesCompleted(UploadValuesCompletedEventHandler value) { }

	public void remove_WriteStreamClosed(WriteStreamClosedEventHandler value) { }

	[CompilerGenerated]
	public void set_AllowReadStreamBuffering(bool value) { }

	[CompilerGenerated]
	public void set_AllowWriteStreamBuffering(bool value) { }

	public void set_BaseAddress(string value) { }

	[CompilerGenerated]
	public void set_CachePolicy(RequestCachePolicy value) { }

	public void set_Credentials(ICredentials value) { }

	public void set_Encoding(Encoding value) { }

	public void set_Headers(WebHeaderCollection value) { }

	public void set_Proxy(IWebProxy value) { }

	public void set_QueryString(NameValueCollection value) { }

	public void set_UseDefaultCredentials(bool value) { }

	private AsyncOperation StartAsyncOperation(object userToken) { }

	private void StartOperation() { }

	private static void ThrowIfNull(object argument, string parameterName) { }

	private Byte[] UploadBits(WebRequest request, Stream readStream, Byte[] buffer, int chunkSize, Byte[] header, Byte[] footer) { }

	[AsyncStateMachine(typeof(<UploadBitsAsync>d__152))]
	private void UploadBitsAsync(WebRequest request, Stream readStream, Byte[] buffer, int chunkSize, Byte[] header, Byte[] footer, AsyncOperation asyncOp, Action<Byte[], Exception, AsyncOperation> completionDelegate) { }

	public Byte[] UploadData(Uri address, string method, Byte[] data) { }

	public Byte[] UploadData(Uri address, Byte[] data) { }

	public Byte[] UploadData(string address, Byte[] data) { }

	public Byte[] UploadData(string address, string method, Byte[] data) { }

	public void UploadDataAsync(Uri address, string method, Byte[] data, object userToken) { }

	public void UploadDataAsync(Uri address, string method, Byte[] data) { }

	public void UploadDataAsync(Uri address, Byte[] data) { }

	private Byte[] UploadDataInternal(Uri address, string method, Byte[] data, out WebRequest request) { }

	public Task<Byte[]> UploadDataTaskAsync(string address, string method, Byte[] data) { }

	public Task<Byte[]> UploadDataTaskAsync(Uri address, Byte[] data) { }

	public Task<Byte[]> UploadDataTaskAsync(string address, Byte[] data) { }

	public Task<Byte[]> UploadDataTaskAsync(Uri address, string method, Byte[] data) { }

	public Byte[] UploadFile(Uri address, string method, string fileName) { }

	public Byte[] UploadFile(string address, string fileName) { }

	public Byte[] UploadFile(string address, string method, string fileName) { }

	public Byte[] UploadFile(Uri address, string fileName) { }

	public void UploadFileAsync(Uri address, string fileName) { }

	public void UploadFileAsync(Uri address, string method, string fileName) { }

	public void UploadFileAsync(Uri address, string method, string fileName, object userToken) { }

	public Task<Byte[]> UploadFileTaskAsync(string address, string fileName) { }

	public Task<Byte[]> UploadFileTaskAsync(Uri address, string fileName) { }

	public Task<Byte[]> UploadFileTaskAsync(string address, string method, string fileName) { }

	public Task<Byte[]> UploadFileTaskAsync(Uri address, string method, string fileName) { }

	public string UploadString(Uri address, string method, string data) { }

	public string UploadString(string address, string method, string data) { }

	public string UploadString(Uri address, string data) { }

	public string UploadString(string address, string data) { }

	public void UploadStringAsync(Uri address, string data) { }

	public void UploadStringAsync(Uri address, string method, string data, object userToken) { }

	public void UploadStringAsync(Uri address, string method, string data) { }

	public Task<String> UploadStringTaskAsync(string address, string data) { }

	public Task<String> UploadStringTaskAsync(string address, string method, string data) { }

	public Task<String> UploadStringTaskAsync(Uri address, string data) { }

	public Task<String> UploadStringTaskAsync(Uri address, string method, string data) { }

	public Byte[] UploadValues(Uri address, NameValueCollection data) { }

	public Byte[] UploadValues(string address, NameValueCollection data) { }

	public Byte[] UploadValues(Uri address, string method, NameValueCollection data) { }

	public Byte[] UploadValues(string address, string method, NameValueCollection data) { }

	public void UploadValuesAsync(Uri address, NameValueCollection data) { }

	public void UploadValuesAsync(Uri address, string method, NameValueCollection data) { }

	public void UploadValuesAsync(Uri address, string method, NameValueCollection data, object userToken) { }

	public Task<Byte[]> UploadValuesTaskAsync(Uri address, NameValueCollection data) { }

	public Task<Byte[]> UploadValuesTaskAsync(string address, string method, NameValueCollection data) { }

	public Task<Byte[]> UploadValuesTaskAsync(string address, NameValueCollection data) { }

	public Task<Byte[]> UploadValuesTaskAsync(Uri address, string method, NameValueCollection data) { }

	private static string UrlEncode(string str) { }

	private static Byte[] UrlEncodeBytesToBytesInternal(Byte[] bytes, int offset, int count, bool alwaysCreateReturnValue) { }

}

