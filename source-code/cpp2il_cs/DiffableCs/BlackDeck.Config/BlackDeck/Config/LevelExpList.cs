namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class LevelExpList : ILevelExpList
{
	[SerializeField]
	internal List<Int32> Values; //Field offset: 0x10

	private override IReadOnlyList<Int32> BlackDeck.ILevelExpList.Values
	{
		private get { } //Length: 8
	}

	public LevelExpList() { }

	private override IReadOnlyList<Int32> BlackDeck.ILevelExpList.get_Values() { }

}

