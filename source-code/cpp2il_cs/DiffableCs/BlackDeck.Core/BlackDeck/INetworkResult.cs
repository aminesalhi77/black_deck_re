namespace BlackDeck;

public interface INetworkResult
{

	[JsonIgnore]
	public bool IsOk
	{
		 get { } //Length: 0
	}

	public bool get_IsOk() { }

}

