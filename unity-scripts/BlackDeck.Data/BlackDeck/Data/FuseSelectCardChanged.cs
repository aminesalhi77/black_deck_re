namespace BlackDeck.Data;

public sealed class FuseSelectCardChanged : IFuseSelectCardChanged, IDataEventBase, IEventBase
{
	public string FuseId { get; }

	public int SlotIndex { get; }

	public string FullCardId { get; }

	public FuseSelectCardChanged(string fuseId, int slotIndex, string fullCardId)
	{
	}
}
