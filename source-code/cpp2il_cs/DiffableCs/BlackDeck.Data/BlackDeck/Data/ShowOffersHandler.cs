namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class ShowOffersHandler : DataHandlerBase<ShowOffersRequest, ShowOffersResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataOfferActive, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__5_0(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public IDataOfferActive offerProgress; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IDataModelMission, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal bool <IsShowGrowthFundOffer>b__0(IDataModelMission x) { }

	}

	private readonly HashSet<String> _displayedOffersIds; //Field offset: 0x10
	private readonly HashSet<String> _displayedOffersGroups; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly List<ValueTuple`2<IDataOfferActive, Boolean>> _showQueue; //Field offset: 0x20
	private DataPlayer _player; //Field offset: 0x28
	private IConfig _config; //Field offset: 0x30

	public ShowOffersHandler() { }

	private void AddQueue(IDataOfferActive progress, bool isFirstShow) { }

	private bool CheckDisplayArea(OfferDisplayArea configPlace, OfferDisplayArea triggerPlace) { }

	private List<String> GetAvailableSeasonSummonWeekPopUpIds(IDataRequestContext context) { }

	private ValueTuple<IReadOnlyList`1<String>, IReadOnlyList`1<String>> GetFeatureLiveOpsWindows(IDataRequestContext context, OfferDisplayArea requestDisplayArea) { }

	protected virtual bool HandleRequest(ShowOffersRequest request, IDataRequestContext context) { }

	private bool IsFirstShow(IDataOfferActive progress) { }

	private bool IsShowCooldown(IDataOfferActive progress, DateTime serverTime) { }

	private bool IsShowGrowthFundOffer(IDataOfferActive offerProgress, IDataRequestContext context) { }

	private void SetShowCooldown(IDataOfferActive progress, DateTime serverTime) { }

	private bool ShouldShowGuildFragmentsPopUp(ShowOffersRequest request) { }

	private bool ShowShowDailyRewardsPopUp(ShowOffersRequest request) { }

}

