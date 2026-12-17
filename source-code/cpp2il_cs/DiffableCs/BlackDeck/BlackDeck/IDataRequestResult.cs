namespace BlackDeck;

[NullableContext(1)]
public interface IDataRequestResult
{

	[JsonIgnore]
	public IReadOnlyList<IDataEventBase> Events
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataEventBase> get_Events() { }

}

