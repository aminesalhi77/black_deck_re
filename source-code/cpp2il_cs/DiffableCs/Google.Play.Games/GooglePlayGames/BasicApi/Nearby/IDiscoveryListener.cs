namespace GooglePlayGames.BasicApi.Nearby;

[NullableContext(1)]
public interface IDiscoveryListener
{

	public void OnEndpointFound(EndpointDetails discoveredEndpoint) { }

	public void OnEndpointLost(string lostEndpointId) { }

}

