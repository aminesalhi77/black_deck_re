using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureOffers : FeatureBase, IFeatureOffers, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CBuyOffer_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDataOfferActive offer;

		private UniTask<OfferPurchaseRequest>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRemoveFlashOffer_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDataOfferActive offer;

		private UniTask<RemoveOfferRequest>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private IDataOfferActive _temp;

	private UniTask _showOffers;

	private bool _isShowOffersAtLogin;

	private IFeatureUnlock _featureUnlock;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureSeason _featureSeason;

	private IFeatureGuilds _featureGuilds;

	private IFeaturePlayer _featurePlayer;

	private IFeatureMissions _featureMissions;

	private IXPBoostFeature _xpBoostFeature;

	private FeatureCustomOfferBehaviour _featureCustomOfferBehaviour;

	private DataFeatureOffers _dataFeatureOffers;

	private DataFeatureRank _dataFeatureRank;

	[CompilerGenerated]
	private Action m_OnOffersChanged;

	[CompilerGenerated]
	private Action<string, IReadOnlyList<IDataModelItem>> m_OnBuyOffer;

	public IReadOnlyList<IDataOfferActive> AllOffers => null;

	public event Action OnOffersChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<string, IReadOnlyList<IDataModelItem>> OnBuyOffer
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void InvokeOnOffersChanged()
	{
	}

	private void InvokeOnBuyOffer(IEventBase eventBase)
	{
	}

	private void InvokeOnDayCircleChanged()
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public UniTask ShowOffers(bool isLogin, DataTypes.OfferDisplayArea displayArea)
	{
		return default;
	}

	public void ShowOfferPopUp(IDataOfferActive progress, DataTypes.SourceType source, bool isAutoOpen, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.OnClosePrevious)
	{
	}

	public void DisableAlert(string id, Action onComplete = null)
	{
	}

	public bool IsActiveOffer(IOfferConfig config, IDataOfferActive active)
	{
		return false;
	}

	public bool CheckBuyOffer(IDataOfferActive offer)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CBuyOffer_003Ed__31))]
	public UniTask BuyOffer(IDataOfferActive offer)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRemoveFlashOffer_003Ed__32))]
	public UniTask RemoveFlashOffer(IDataOfferActive offer)
	{
		return default;
	}

	public IReadOnlyList<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false)
	{
		return null;
	}

	public IReadOnlyList<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false)
	{
		return null;
	}

	public IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig)
	{
		return null;
	}

	public IOfferConfig GetHeadGroupOfferConfig(IOfferConfig offerConfig)
	{
		return null;
	}

	public IReadOnlyList<IDataOfferActive> GetActiveOffers()
	{
		return null;
	}

	public IEnumerable<IDataOfferActive> GetActiveCardSkinOffers()
	{
		return null;
	}

	public bool IsActiveSkinOffer(IConfigCardSkin configCardSkin)
	{
		return false;
	}

	public IReadOnlyList<IDataOfferActive> GetActiveAlertsNoPopUpOffers()
	{
		return null;
	}

	public IDataOfferActive? GetActiveGrowthFundOffer(DataTypes.OfferDisplayArea displayArea)
	{
		return null;
	}

	public IReadOnlyList<IDataOfferActive> GetShopOffers()
	{
		return null;
	}

	public IReadOnlyList<IDataOfferActive> GetMainMenuIconOffers()
	{
		return null;
	}

	public IReadOnlyList<IDataOfferActive> GetGuildLobbyIconOffers()
	{
		return null;
	}

	public IEnumerable<IDataSegment> GetPlayerSegments(Func<IDataSegment, bool> predicate)
	{
		return null;
	}

	private bool GetCalendarClaimAlert(IDataOfferActive offer)
	{
		return false;
	}

	public int GetCalendarClaimAlerts()
	{
		return 0;
	}

	public IReadOnlyList<IDataOfferActive> GetActiveAlertsProgressNoPopUpOffers()
	{
		return null;
	}

	public bool IsAlertEnable(IDataOfferActive offer)
	{
		return false;
	}

	public DateTime GetLoginCalendarRewardNextTime()
	{
		return default;
	}

	public TimeSpan GetLoginCalendarRewardNextLeftTime()
	{
		return default;
	}

	public IDataOfferActive GetLoginCalendarOfferAvailable(IDataOfferActive offer)
	{
		return null;
	}

	public void SetEquipmentsAsMultiSelectAttributes(IReadOnlyList<IDataModelItem> items)
	{
	}

	public void SetEquipmentsAsRandomSecondaryAttributes(IReadOnlyList<IDataModelItem> items)
	{
	}

	private void OnShowOfferRequest(bool isLogin, DataTypes.OfferDisplayArea displayArea, ShowOffersResult result)
	{
	}

	private void ShowTowerPopUps(bool isLogin)
	{
	}

	private void ShowGuildPopUps()
	{
	}

	private void ShowLiveOpsStartPopUps(ShowOffersResult result)
	{
	}

	private void ShowSeasonNewWeekPopUps(ShowOffersResult result)
	{
	}

	private static void ShowLiveOpsEndPopUps(ShowOffersResult result)
	{
	}

	private void ShowOffer(IReadOnlyList<(IDataOfferActive, bool)> showQueue, bool isLogin, List<DataTypes.CurrencyType> types)
	{
	}

	private void TryShowTower()
	{
	}

	private void DayCircleChanged()
	{
	}

	private void ShowUnlockFeature(ConfigEnums.LockFeature feature)
	{
	}

	private void ShowOfferPopUpInternal(IDataOfferActive progress, DataTypes.SourceType source, bool isAutoOpen, ConfigEnums.WindowOpenWhen condition)
	{
	}
}
