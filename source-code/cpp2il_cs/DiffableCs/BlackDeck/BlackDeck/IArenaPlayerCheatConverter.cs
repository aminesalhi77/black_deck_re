namespace BlackDeck;

[NullableContext(1)]
public interface IArenaPlayerCheatConverter
{

	[NullableContext(2)]
	public IDataModelArenaPlayer ParseJson() { }

	public void ToReadableFormat(IDataModelArenaPlayer source) { }

}

