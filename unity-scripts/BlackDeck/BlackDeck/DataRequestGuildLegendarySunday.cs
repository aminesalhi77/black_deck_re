namespace BlackDeck;

public sealed class DataRequestGuildLegendarySunday : BaseRequest<DataRequestGuildLegendarySunday, DataResultGuildLegendarySunday>
{
	public bool IsLegendarySundayActive { get; }

	public DataRequestGuildLegendarySunday(bool isLegendarySundayActive)
	{
	}
}
