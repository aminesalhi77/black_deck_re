namespace BlackDeck;

public class DataFragmentSummonEvent : IDataFragmentSummonEvent, IDataEventBase, IEventBase
{
	public IConfigCard CardConfig { get; set; }
}
