namespace BlackDeck;

[NullableContext(1)]
public interface IConfigFusion
{

	public IReadOnlyList<IConfigFuseCard> ConfigFuseCards
	{
		 get { } //Length: 0
	}

	public IConfigFuseCard Get(string id) { }

	public IReadOnlyList<IConfigFuseCard> get_ConfigFuseCards() { }

	public IReadOnlyList<IConfigFuseCard> GetAllMainFuses() { }

	public IConfigFuseResources GetResources(string fuseId, int slotIndex) { }

	public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id) { }

	public bool HaseFuseWithId(string id) { }

}

