using System.Net.WebSockets;
using System.Security.Principal;
using System.Threading.Tasks;

namespace System.Net;

public sealed class HttpListenerContext
{
	private HttpListenerRequest request;

	private HttpListenerResponse response;

	private IPrincipal user;

	private HttpConnection cnc;

	private string error;

	private int err_status;

	internal HttpListener Listener;

	internal int ErrorStatus
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal string ErrorMessage
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool HaveError => false;

	internal HttpConnection Connection => null;

	public HttpListenerRequest Request => null;

	public HttpListenerResponse Response => null;

	public IPrincipal User => null;

	internal HttpListenerContext(HttpConnection cnc)
	{
	}

	internal void ParseAuthentication(AuthenticationSchemes expectedSchemes)
	{
	}

	internal IPrincipal ParseBasicAuthentication(string authData)
	{
		return null;
	}

	[System.MonoTODO]
	public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol)
	{
		return null;
	}

	[System.MonoTODO]
	public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, TimeSpan keepAliveInterval)
	{
		return null;
	}

	[System.MonoTODO]
	public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval)
	{
		return null;
	}

	[System.MonoTODO]
	public Task<HttpListenerWebSocketContext> AcceptWebSocketAsync(string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval, ArraySegment<byte> internalBuffer)
	{
		return null;
	}

	internal HttpListenerContext()
	{
	}
}
