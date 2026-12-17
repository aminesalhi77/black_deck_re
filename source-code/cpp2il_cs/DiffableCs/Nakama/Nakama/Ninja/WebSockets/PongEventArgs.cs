namespace Nakama.Ninja.WebSockets;

public class PongEventArgs : EventArgs
{
	[CompilerGenerated]
	private ArraySegment<Byte> <Payload>k__BackingField; //Field offset: 0x10

	private ArraySegment<Byte> Payload
	{
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public PongEventArgs(ArraySegment<Byte> payload) { }

	[CompilerGenerated]
	private void set_Payload(ArraySegment<Byte> value) { }

}

