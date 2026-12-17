namespace System.Net.Sockets;

public class TcpListener
{
	private IPEndPoint m_ServerSocketEP;

	private Socket m_ServerSocket;

	private bool m_Active;

	private bool m_ExclusiveAddressUse;

	public TcpListener(IPAddress localaddr, int port)
	{
	}

	public void Start(int backlog)
	{
	}

	public void Stop()
	{
	}

	public IAsyncResult BeginAcceptTcpClient(AsyncCallback callback, object state)
	{
		return null;
	}

	public TcpClient EndAcceptTcpClient(IAsyncResult asyncResult)
	{
		return null;
	}
}
