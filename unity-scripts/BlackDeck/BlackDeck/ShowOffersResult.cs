using System.Collections.Generic;

namespace BlackDeck;

public class ShowOffersResult : BaseResult
{
	public IDataOfferActive LoginCalendarOffer;

	public bool IsShowDailyRewards;

	public bool IsShowXpBoostPopUp;

	public bool IsShowGuildFragmentsPopUp;

	public List<string> SeasonSummonWeekPopUps;

	public IReadOnlyList<(IDataOfferActive, bool)> ShowQueue;

	public IReadOnlyList<string> LiveOpsStartWindowIds;

	public IReadOnlyList<string> LiveOpsFinishWindowIds;
}
