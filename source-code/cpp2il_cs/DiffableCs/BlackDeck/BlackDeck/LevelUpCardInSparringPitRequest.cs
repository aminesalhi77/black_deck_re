namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class LevelUpCardInSparringPitRequest : BaseRequest<LevelUpCardInSparringPitRequest, LevelUpCardInSparringPitResult>
{
	public DateTime TimeNow; //Field offset: 0x48
	public int SlotIndex; //Field offset: 0x50
	public string CardId; //Field offset: 0x58
	public int SlotExp; //Field offset: 0x60
	public double SlotLeftTimeForLevelUp; //Field offset: 0x68

	public LevelUpCardInSparringPitRequest() { }

}

