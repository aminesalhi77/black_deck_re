namespace TcpServer;

[Nullable(0)]
[NullableContext(1)]
public class TcpClientState
{
	[CompilerGenerated]
	private TcpClient <TcpClient>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Byte[] <Buffer>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProtoFilter <Prot>k__BackingField; //Field offset: 0x20

	public private Byte[] Buffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkStream NetworkStream
	{
		 get { } //Length: 28
	}

	public private ProtoFilter Prot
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

	public TcpClientState(TcpClient tcpClient, Byte[] buffer, ProtoFilter prot) { }

	[CompilerGenerated]
	public Byte[] get_Buffer() { }

	public NetworkStream get_NetworkStream() { }

	[CompilerGenerated]
	public ProtoFilter get_Prot() { }

	[CompilerGenerated]
	public TcpClient get_TcpClient() { }

	[CompilerGenerated]
	private void set_Buffer(Byte[] value) { }

	[CompilerGenerated]
	private void set_Prot(ProtoFilter value) { }

	[CompilerGenerated]
	private void set_TcpClient(TcpClient value) { }

}

