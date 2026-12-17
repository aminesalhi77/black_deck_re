namespace BlackDeck.Config;

public class Tribe : ITribe
{
	private readonly ConfigTribe _configTribe;

	public int TribeId { get; }

	public string Tag => null;

	public string Icon => null;

	public Tribe(int id, ConfigTribe configTribe)
	{
	}
}
