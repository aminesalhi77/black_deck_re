namespace TcpServer;

[Nullable(0)]
[NullableContext(1)]
public class SimpleProtocolFilter : ProtoFilter
{
	private Byte[] buf; //Field offset: 0x10
	private int HEADER_SIZE; //Field offset: 0x18
	private List<String> msgs; //Field offset: 0x20

	public SimpleProtocolFilter() { }

	private static Byte[] Combine(Byte[] first, Byte[] second) { }

	public override void input(Byte[] data) { }

	public Byte[] pack(string content) { }

	public Byte[] Slice(Byte[] source, int start, int end) { }

	public override List<String> swap_msgs() { }

}

