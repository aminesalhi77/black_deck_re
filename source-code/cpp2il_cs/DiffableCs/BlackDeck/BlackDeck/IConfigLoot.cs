namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLoot
{

	public IReadOnlyList<IGameItemGroup> Groups
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IGameItemGroup> get_Groups() { }

	public IGameItemGroup GetGroup(string groupId) { }

}

