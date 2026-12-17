namespace BlackDeck;

public interface IArenaPlayerCheatConverter
{
	void ToReadableFormat(IDataModelArenaPlayer source);

	IDataModelArenaPlayer? ParseJson();
}
