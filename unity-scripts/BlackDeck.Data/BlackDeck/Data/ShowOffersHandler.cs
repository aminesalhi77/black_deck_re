using System;
using System.Collections.Generic;

namespace BlackDeck.Data;

internal class ShowOffersHandler : DataHandlerBase<ShowOffersRequest, ShowOffersResult>
{
	private readonly HashSet<string> _displayedOffersIds;

	private readonly HashSet<string> _displayedOffersGroups;

	private readonly List<(IDataOfferActive, bool)> _showQueue;

	private DataPlayer _player;

	private IConfig _config;

	protected override bool HandleRequest(ShowOffersRequest request, IDataRequestContext context)
	{
		return false;
	}

	private List<string> GetAvailableSeasonSummonWeekPopUpIds(IDataRequestContext context)
	{
		return null;
	}

	private bool ShouldShowGuildFragmentsPopUp(ShowOffersRequest request)
	{
		return false;
	}

	private bool ShowShowDailyRewardsPopUp(ShowOffersRequest request)
	{
		return false;
	}

	private (IReadOnlyList<string>, IReadOnlyList<string>) GetFeatureLiveOpsWindows(IDataRequestContext context, DataTypes.OfferDisplayArea requestDisplayArea)
	{
		return default;
	}

	private void AddQueue(IDataOfferActive progress, bool isFirstShow)
	{
	}

	private bool IsFirstShow(IDataOfferActive progress)
	{
		return false;
	}

	private bool IsShowCooldown(IDataOfferActive progress, DateTime serverTime)
	{
		return false;
	}

	private void SetShowCooldown(IDataOfferActive progress, DateTime serverTime)
	{
	}

	private bool IsShowGrowthFundOffer(IDataOfferActive offerProgress, IDataRequestContext context)
	{
		return false;
	}

	private bool CheckDisplayArea(DataTypes.OfferDisplayArea configPlace, DataTypes.OfferDisplayArea triggerPlace)
	{
		return false;
	}
}
