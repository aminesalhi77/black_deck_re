namespace Grpc.Net.Client.Internal;

internal interface ISystemClock
{

	public DateTime UtcNow
	{
		 get { } //Length: 0
	}

	public DateTime get_UtcNow() { }

}

