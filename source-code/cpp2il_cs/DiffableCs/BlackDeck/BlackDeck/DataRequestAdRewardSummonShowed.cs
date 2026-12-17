namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestAdRewardSummonShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardSummonShowed, DataResultAdRewardSummonShowed>
{
	public bool IsSkipTicket; //Field offset: 0x60

	[JsonConstructor]
	public DataRequestAdRewardSummonShowed() { }

	public DataRequestAdRewardSummonShowed(SourceData source, string place, bool isSkipTicket) { }

}

