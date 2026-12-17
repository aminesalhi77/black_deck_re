namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureSparringPit : DataFeatureBase
{
	private DataFeatureTimer _dataFeatureTimer; //Field offset: 0x20

	public DataFeatureSparringPit() { }

	public IDataModelSparringPitSlot GetSlot(int slotIndex) { }

	public int GetSlotExp(int slotIndex, IDeckCard card) { }

	public TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

