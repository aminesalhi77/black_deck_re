using System;

namespace Nakama.Ninja.WebSockets;

public class PongEventArgs : EventArgs
{
	private ArraySegment<byte> Payload { set; }

	public PongEventArgs(ArraySegment<byte> payload)
	{
	}
}
