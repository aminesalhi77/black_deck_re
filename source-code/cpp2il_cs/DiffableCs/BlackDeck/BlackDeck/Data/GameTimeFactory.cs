namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public static class GameTimeFactory
{
	private static IDataPlayer _playerData; //Field offset: 0x0

	public static IGameTime Create(DateTime dateTime) { }

	public static void Setup(IDataPlayer playerData) { }

}

