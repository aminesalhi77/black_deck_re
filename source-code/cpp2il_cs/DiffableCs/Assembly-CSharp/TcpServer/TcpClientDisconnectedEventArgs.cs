namespace TcpServer;

[Nullable(0)]
[NullableContext(1)]
public class TcpClientDisconnectedEventArgs : EventArgs
{
	[CompilerGenerated]
	private TcpClient <TcpClient>k__BackingField; //Field offset: 0x10

	public private TcpClient TcpClient
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public TcpClientDisconnectedEventArgs(TcpClient tcpClient) { }

	[CompilerGenerated]
	public TcpClient get_TcpClient() { }

	[CompilerGenerated]
	private void set_TcpClient(TcpClient value) { }

}

