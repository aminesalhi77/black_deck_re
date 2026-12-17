using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

namespace System.Net;

internal sealed class HttpConnection
{
	private enum InputState
	{
		RequestLine = 0,
		Headers = 1
	}

	private enum LineState
	{
		None = 0,
		CR = 1,
		LF = 2
	}

	private static AsyncCallback onread_cb;

	private const int BufferSize = 8192;

	private Socket sock;

	private Stream stream;

	private EndPointListener epl;

	private MemoryStream ms;

	private byte[] buffer;

	private HttpListenerContext context;

	private StringBuilder current_line;

	private ListenerPrefix prefix;

	private RequestStream i_stream;

	private ResponseStream o_stream;

	private bool chunked;

	private int reuses;

	private bool context_bound;

	private bool secure;

	private X509Certificate cert;

	private int s_timeout;

	private Timer timer;

	private IPEndPoint local_ep;

	private HttpListener last_listener;

	private int[] client_cert_errors;

	private X509Certificate2 client_cert;

	private SslStream ssl_stream;

	private InputState input_state;

	private LineState line_state;

	private int position;

	internal SslStream SslStream => null;

	internal int[] ClientCertificateErrors => null;

	internal X509Certificate2 ClientCertificate => null;

	public bool IsClosed => false;

	public int Reuses => 0;

	public IPEndPoint LocalEndPoint => null;

	public IPEndPoint RemoteEndPoint => null;

	public bool IsSecure => false;

	public ListenerPrefix Prefix
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public HttpConnection(Socket sock, EndPointListener epl, bool secure, X509Certificate cert)
	{
	}

	private void Init()
	{
	}

	private void OnTimeout(object unused)
	{
	}

	public void BeginReadRequest()
	{
	}

	public RequestStream GetRequestStream(bool chunked, long contentlength)
	{
		return null;
	}

	public ResponseStream GetResponseStream()
	{
		return null;
	}

	private static void OnRead(IAsyncResult ares)
	{
	}

	private void OnReadInternal(IAsyncResult ares)
	{
	}

	private void RemoveConnection()
	{
	}

	private bool ProcessInput(MemoryStream ms)
	{
		return false;
	}

	private string ReadLine(byte[] buffer, int offset, int len, ref int used)
	{
		return null;
	}

	public void SendError(string msg, int status)
	{
	}

	public void SendError()
	{
	}

	private void Unbind()
	{
	}

	public void Close()
	{
	}

	private void CloseSocket()
	{
	}

	internal void Close(bool force_close)
	{
	}
}
