namespace BlackDeck;

public class NetworkPlayerSettings
{
	public bool IsBanned; //Field offset: 0x10
	[Nullable(1)]
	public FeaturesBan FeaturesBan; //Field offset: 0x18

	public NetworkPlayerSettings() { }

}

