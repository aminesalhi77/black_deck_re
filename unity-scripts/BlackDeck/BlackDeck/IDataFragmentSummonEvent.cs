namespace BlackDeck;

public interface IDataFragmentSummonEvent : IDataEventBase, IEventBase
{
	IConfigCard CardConfig { get; }
}
