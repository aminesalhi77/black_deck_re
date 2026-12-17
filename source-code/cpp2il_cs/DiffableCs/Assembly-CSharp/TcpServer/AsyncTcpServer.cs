namespace TcpServer;

[Nullable(0)]
[NullableContext(1)]
public class AsyncTcpServer : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public TcpClientState internalClient; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal TcpClientState <HandleTcpClientAccepted>b__0(string n, TcpClientState o) { }

	}

	private TcpListener _listener; //Field offset: 0x10
	private ConcurrentDictionary<String, TcpClientState> _clients; //Field offset: 0x18
	private bool _disposed; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsRunning>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private IPAddress <Address>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Port>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Encoding <Encoding>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private EventHandler<TcpDatagramReceivedEventArgs`1<Byte[]>> DatagramReceived; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler<TcpDatagramReceivedEventArgs`1<String>> PlaintextReceived; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler<TcpClientConnectedEventArgs> ClientConnected; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler<TcpClientDisconnectedEventArgs> ClientDisconnected; //Field offset: 0x58

	public event EventHandler<TcpClientConnectedEventArgs> ClientConnected
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event EventHandler<TcpClientDisconnectedEventArgs> ClientDisconnected
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event EventHandler<TcpDatagramReceivedEventArgs`1<Byte[]>> DatagramReceived
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event EventHandler<TcpDatagramReceivedEventArgs`1<String>> PlaintextReceived
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public private IPAddress Address
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Encoding Encoding
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private bool IsRunning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private int Port
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public AsyncTcpServer(int listenPort) { }

	public AsyncTcpServer(IPEndPoint localEP) { }

	public AsyncTcpServer(IPAddress localIPAddress, int listenPort) { }

	[CompilerGenerated]
	public void add_ClientConnected(EventHandler<TcpClientConnectedEventArgs> value) { }

	[CompilerGenerated]
	public void add_ClientDisconnected(EventHandler<TcpClientDisconnectedEventArgs> value) { }

	[CompilerGenerated]
	public void add_DatagramReceived(EventHandler<TcpDatagramReceivedEventArgs`1<Byte[]>> value) { }

	[CompilerGenerated]
	public void add_PlaintextReceived(EventHandler<TcpDatagramReceivedEventArgs`1<String>> value) { }

	private void ContinueAcceptTcpClient(TcpListener tcpListener) { }

	private void ContinueReadBuffer(TcpClientState internalClient, NetworkStream networkStream) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public IPAddress get_Address() { }

	[CompilerGenerated]
	public Encoding get_Encoding() { }

	[CompilerGenerated]
	public bool get_IsRunning() { }

	[CompilerGenerated]
	public int get_Port() { }

	private void GuardRunning() { }

	private void HandleDatagramReceived(IAsyncResult ar) { }

	private void HandleDatagramWritten(IAsyncResult ar) { }

	private void HandleTcpClientAccepted(IAsyncResult ar) { }

	private void RaiseClientConnected(TcpClient tcpClient) { }

	private void RaiseClientDisconnected(TcpClient tcpClient) { }

	private void RaiseDatagramReceived(TcpClientState sender, Byte[] datagram) { }

	private void RaisePlaintextReceived(TcpClientState sender, Byte[] datagram) { }

	[CompilerGenerated]
	public void remove_ClientConnected(EventHandler<TcpClientConnectedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_ClientDisconnected(EventHandler<TcpClientDisconnectedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_DatagramReceived(EventHandler<TcpDatagramReceivedEventArgs`1<Byte[]>> value) { }

	[CompilerGenerated]
	public void remove_PlaintextReceived(EventHandler<TcpDatagramReceivedEventArgs`1<String>> value) { }

	public void Send(TcpClient tcpClient, Byte[] datagram) { }

	public void Send(TcpClient tcpClient, string datagram) { }

	public void SendToAll(string datagram) { }

	public void SendToAll(Byte[] datagram) { }

	[CompilerGenerated]
	private void set_Address(IPAddress value) { }

	[CompilerGenerated]
	public void set_Encoding(Encoding value) { }

	[CompilerGenerated]
	private void set_IsRunning(bool value) { }

	[CompilerGenerated]
	private void set_Port(int value) { }

	public AsyncTcpServer Start(int backlog) { }

	public AsyncTcpServer Start() { }

	public AsyncTcpServer Stop() { }

	public void SyncSend(TcpClient tcpClient, Byte[] datagram) { }

	public void SyncSend(TcpClient tcpClient, string datagram) { }

	public void SyncSendToAll(Byte[] datagram) { }

	public void SyncSendToAll(string datagram) { }

}

