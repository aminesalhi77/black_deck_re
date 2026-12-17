namespace TcpServer;

[NullableContext(1)]
public interface ProtoFilter
{

	public void input(Byte[] data) { }

	public List<String> swap_msgs() { }

}

