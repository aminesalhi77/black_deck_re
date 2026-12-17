namespace System.Net.Sockets;

public class TcpClient : IDisposable
{
	private Socket m_ClientSocket; //Field offset: 0x10
	private bool m_Active; //Field offset: 0x18
	private NetworkStream m_DataStream; //Field offset: 0x20
	private AddressFamily m_Family; //Field offset: 0x28
	private bool m_CleanedUp; //Field offset: 0x2C

	public Socket Client
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Connected
	{
		 get { } //Length: 28
	}

	public int ReceiveBufferSize
	{
		 get { } //Length: 12
	}

	public TcpClient() { }

	public TcpClient(AddressFamily family) { }

	internal TcpClient(Socket acceptedSocket) { }

	public IAsyncResult BeginConnect(string host, int port, AsyncCallback requestCallback, object state) { }

	public IAsyncResult BeginConnect(IPAddress address, int port, AsyncCallback requestCallback, object state) { }

	public void Connect(string hostname, int port) { }

	public void Connect(IPEndPoint remoteEP) { }

	public Task ConnectAsync(IPAddress address, int port) { }

	public Task ConnectAsync(string host, int port) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	public void EndConnect(IAsyncResult asyncResult) { }

	protected virtual void Finalize() { }

	public Socket get_Client() { }

	public bool get_Connected() { }

	public int get_ReceiveBufferSize() { }

	public NetworkStream GetStream() { }

	private void initialize() { }

	private int numericOption(SocketOptionLevel optionLevel, SocketOptionName optionName) { }

	public void set_Client(Socket value) { }

}

