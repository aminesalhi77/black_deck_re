namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestAdRewardNotEnoughShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardNotEnoughShowed, DataResultAdRewardNotEnoughShowed>
{
	public bool IsStamina; //Field offset: 0x60
	public bool IsSkipTicket; //Field offset: 0x61

	[JsonConstructor]
	public DataRequestAdRewardNotEnoughShowed() { }

	public DataRequestAdRewardNotEnoughShowed(SourceData source, string place, bool isStamina, bool isSkipTicket) { }

}

