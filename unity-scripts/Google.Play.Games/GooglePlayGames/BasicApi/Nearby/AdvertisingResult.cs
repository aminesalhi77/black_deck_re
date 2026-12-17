namespace GooglePlayGames.BasicApi.Nearby;

public struct AdvertisingResult(ResponseStatus status, string localEndpointName)
{
	private readonly ResponseStatus mStatus = (ResponseStatus)0;

	private readonly string mLocalEndpointName = null;

	public bool Succeeded => false;

	public ResponseStatus Status => (ResponseStatus)0;

	public string LocalEndpointName => null;
}
