namespace BlackDeck;

public interface IDataModelCardSkin
{
	string SkinId { get; }

	int Level { get; }

	string AttachedCardId { get; }

	bool IsSelected { get; }
}
