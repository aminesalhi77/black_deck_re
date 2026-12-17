namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class DataSprite : IDataSprite
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[SerializeField]
	private int index; //Field offset: 0x18

	public override string ID
	{
		 get { } //Length: 8
	}

	public override int Index
	{
		 get { } //Length: 8
	}

	public DataSprite(string id, int index) { }

	public override string get_ID() { }

	public override int get_Index() { }

}

