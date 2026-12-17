namespace TcpServer;

[Nullable(0)]
[NullableContext(1)]
public class TcpDatagramReceivedEventArgs : EventArgs
{
	[CompilerGenerated]
	private TcpClientState <Client>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private TcpClient <TcpClient>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private T <Datagram>k__BackingField; //Field offset: 0x0

	public private TcpClientState Client
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private T Datagram
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private TcpClient TcpClient
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public TcpDatagramReceivedEventArgs`1(TcpClientState tcpClientState, T datagram) { }

	[CompilerGenerated]
	public TcpClientState get_Client() { }

	[CompilerGenerated]
	public T get_Datagram() { }

	[CompilerGenerated]
	public TcpClient get_TcpClient() { }

	[CompilerGenerated]
	private void set_Client(TcpClientState value) { }

	[CompilerGenerated]
	private void set_Datagram(T value) { }

	[CompilerGenerated]
	private void set_TcpClient(TcpClient value) { }

}

