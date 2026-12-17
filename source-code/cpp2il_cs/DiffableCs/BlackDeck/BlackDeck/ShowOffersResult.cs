namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class ShowOffersResult : BaseResult
{
	public IDataOfferActive LoginCalendarOffer; //Field offset: 0x18
	public bool IsShowDailyRewards; //Field offset: 0x20
	public bool IsShowXpBoostPopUp; //Field offset: 0x21
	public bool IsShowGuildFragmentsPopUp; //Field offset: 0x22
	public List<String> SeasonSummonWeekPopUps; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	public IReadOnlyList<ValueTuple`2<IDataOfferActive, Boolean>> ShowQueue; //Field offset: 0x30
	public IReadOnlyList<String> LiveOpsStartWindowIds; //Field offset: 0x38
	public IReadOnlyList<String> LiveOpsFinishWindowIds; //Field offset: 0x40

	public ShowOffersResult() { }

}

