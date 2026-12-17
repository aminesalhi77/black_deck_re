namespace BlackDeck;

public sealed class NetworkParametersLiveOps : NetworkParametersBase
{
	[Nullable(1)]
	public IReadOnlyList<String> LiveOps; //Field offset: 0x88

	public NetworkParametersLiveOps() { }

}

