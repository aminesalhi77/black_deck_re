namespace BlackDeck.UI;

public abstract class BaseLootPopUpData : WindowData
{
	public IDataModelItem LootItem { get; protected set; }

	public string Description { get; protected set; }
}
