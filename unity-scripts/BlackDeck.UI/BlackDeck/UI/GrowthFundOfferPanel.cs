using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GrowthFundOfferPanel : BaseOfferPanel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimAllAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GrowthFundOfferPanel _003C_003E4__this;

		public CancellationToken token;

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

	private readonly List<PoolElement> _rewards;

	[CompilerGenerated]
	private new Action m_OnCloseOffer;

	[SerializeField]
	private TMP_Text titleLabel;

	[SerializeField]
	private TMP_Text descriptionLabel;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private GameObject saleState;

	[SerializeField]
	private TMP_Text saleText;

	[SerializeField]
	private DownloadImage iconImage;

	[SerializeField]
	private Image backgroundImage;

	[SerializeField]
	private RectTransform totalRewardsContainer;

	[SerializeField]
	private RectTransform buyButtonActiveState;

	[SerializeField]
	private RectTransform claimAllInactiveState;

	[SerializeField]
	private RectTransform claimAllActiveState;

	[SerializeField]
	[Space]
	private EffectScroll effectScroll;

	[SerializeField]
	private GrowthFundDynamicGrid dynamicGrid;

	[Space]
	[SerializeField]
	private bool isEnableScroll;

	private IFeatureMissions _featureMissions;

	private IFeatureRewards _featureRewards;

	private IFeatureTimer _featureTimer;

	private IAssets _assets;

	private IData _data;

	private List<IDataModelMission> _missions;

	private UniTask _activeProcess;

	private bool _isOfferRemove;

	public new event Action OnCloseOffer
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

	public override void OnCreate()
	{
	}

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public void ClaimAll()
	{
	}

	public void ShowPopUpClaimAllLocked()
	{
	}

	public IReadOnlyDictionary<string, object> GetAnalyticsData()
	{
		return null;
	}

	protected override void OnBuyCallBack(string offerId, IReadOnlyList<IDataModelItem> rewards)
	{
	}

	[AsyncStateMachine(typeof(_003CClaimAllAsync_003Ed__33))]
	private UniTask ClaimAllAsync(CancellationToken token)
	{
		return default;
	}

	private void UpdateMissions()
	{
	}

	public void OnClose()
	{
	}

	public void OnBuyTap()
	{
	}

	private void ShowInfo(RectTransform rect, string id)
	{
	}

	private void SetupButton(bool isClaimAvailable)
	{
	}

	private void SetTotalRewards(IEnumerable<IDataModelItem> rewards)
	{
	}

	private bool HasUnclaimedMission()
	{
		return false;
	}

	private float GetStartScrollPosition()
	{
		return 0f;
	}

	private bool IsAllMissionsCollected()
	{
		return false;
	}

	private void RemoveOffer()
	{
	}
}
