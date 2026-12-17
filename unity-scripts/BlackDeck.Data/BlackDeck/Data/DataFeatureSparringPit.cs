using System;

namespace BlackDeck.Data;

public class DataFeatureSparringPit : DataFeatureBase
{
	private DataFeatureTimer _dataFeatureTimer;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public int GetSlotExp(int slotIndex, IDeckCard card)
	{
		return 0;
	}

	public TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card)
	{
		return default;
	}

	public IDataModelSparringPitSlot GetSlot(int slotIndex)
	{
		return null;
	}
}
