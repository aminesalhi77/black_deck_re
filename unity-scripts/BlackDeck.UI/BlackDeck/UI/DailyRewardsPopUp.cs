using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Analytics;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class DailyRewardsPopUp : BaseWindow, IAnalyticsWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimReward_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyRewardsPopUp _003C_003E4__this;

		public CancellationToken token;

		public bool isHide;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	private struct _003CSetupAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public DailyRewardsPopUp _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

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

	[SerializeField]
	[Header("Unique")]
	private Transform tabsRoot;

	[SerializeField]
	private Transform dailyItemsRoot;

	[SerializeField]
	private EffectScroll tabsScrollRect;

	[SerializeField]
	private GrowthFundOfferPanel _growthFundOfferPanel;

	[SerializeField]
	private GameObject bannerState;

	private IFeatureRewards _featureRewards;

	private IFeatureOffers _featureOffers;

	private IFeatureApplication _featureApplication;

	private IAssets _assets;

	private ILocalization _localization;

	private IModuleConfigCards _configCards;

	private IConfigMain _configMain;

	private CancellationToken _token;

	private readonly List<DailyRewardItem> _dailyRewardItems;

	private readonly List<BlockTabButton> _tabs;

	private BlockTabButton _currentTab;

	private IDataOfferActive? _offer;

	private UniTask _claim;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public IReadOnlyDictionary<string, object> ScreenShowAnalytics => null;

	protected override void OnOpen()
	{
	}

	public override void OnCreate()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void Setup()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__24))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private void ShowTab(int index)
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	public override void OnBack()
	{
	}

	public void OnCloseClick()
	{
	}

	private IBaseWindow ShowReward(IReadOnlyList<IDataModelItem> rewards)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CClaimReward_003Ed__32))]
	private UniTask ClaimReward(bool isHide, CancellationToken token)
	{
		return default;
	}

	private void UpdateOffer()
	{
	}
}
