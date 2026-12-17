namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactUpgradeWindowData : WindowData
{
	public IDataModelEquipment Equipment; //Field offset: 0x10
	public IDeckCard DeckCard; //Field offset: 0x18

	public ArtifactUpgradeWindowData() { }

}

