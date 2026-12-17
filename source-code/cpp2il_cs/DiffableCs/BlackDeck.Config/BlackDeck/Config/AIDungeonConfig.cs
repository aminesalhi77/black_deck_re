namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class AIDungeonConfig
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[SerializeField]
	private DataAI bot; //Field offset: 0x18
	[SerializeField]
	private DataAI player; //Field offset: 0x20

	public IDataAI Bot
	{
		 get { } //Length: 8
	}

	public string Id
	{
		 get { } //Length: 8
	}

	public IDataAI Player
	{
		 get { } //Length: 8
	}

	public AIDungeonConfig() { }

	public IDataAI get_Bot() { }

	public string get_Id() { }

	public IDataAI get_Player() { }

}

