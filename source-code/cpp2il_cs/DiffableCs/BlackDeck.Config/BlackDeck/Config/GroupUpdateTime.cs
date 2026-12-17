namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class GroupUpdateTime
{
	[SerializeField]
	private string group; //Field offset: 0x10
	[SerializeField]
	private SerializableDateTimeUtc updateTime; //Field offset: 0x18

	public string Group
	{
		 get { } //Length: 8
	}

	public DateTime UpdateTime
	{
		 get { } //Length: 28
	}

	public GroupUpdateTime() { }

	public string get_Group() { }

	public DateTime get_UpdateTime() { }

}

