namespace BlackDeck.Network;

public class BadRequest : NetworkError
{
	public int GrpcStatusCode { get; }

	public BadRequest(string description, int grpcStatusCode)
		: base(null, null)
	{
	}
}
