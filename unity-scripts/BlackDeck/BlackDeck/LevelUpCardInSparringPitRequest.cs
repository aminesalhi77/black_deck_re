using System;

namespace BlackDeck;

public class LevelUpCardInSparringPitRequest : BaseRequest<LevelUpCardInSparringPitRequest, LevelUpCardInSparringPitResult>
{
	public DateTime TimeNow;

	public int SlotIndex;

	public string CardId;

	public int SlotExp;

	public double SlotLeftTimeForLevelUp;
}
