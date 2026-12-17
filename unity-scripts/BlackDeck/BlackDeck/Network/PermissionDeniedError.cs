namespace BlackDeck.Network;

public class PermissionDeniedError : NetworkError
{
	public int GrpcStatusCode { get; }

	public PermissionDeniedError(string description, int grpcStatusCode)
		: base(null, null)
	{
	}
}
