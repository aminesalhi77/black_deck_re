using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ShopWindow : BaseWindow, ITopPanelWindow
{
	[Serializable]
	private struct ShopTabInfo
	{
		public ConfigEnums.ShopTabs Tab;

		public Transform Parent;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollToOffer_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public ShopWindow _003C_003E4__this;

		public string offerId;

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

	[CompilerGenerated]
	private sealed class _003CStartScrollTo_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ShopWindow _003C_003E4__this;

		public BaseElement element;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CStartScrollTo_003Ed__41(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[SerializeField]
	private List<ShopTabInfo> shopTabs;

	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	private ScrollRect scroll;

	[SerializeField]
	private CardSkinsShopContent cardSkinsShopContent;

	[SerializeField]
	private OffersPanel offersPanel;

	[SerializeField]
	private ShopSubscriptionSelector subscriptionSelector;

	[Space]
	[SerializeField]
	private Canvas backButtonCanvas;

	[SerializeField]
	private Canvas shadowCanvas;

	[Space]
	[SerializeField]
	private GameObject offersNormalTabState;

	[SerializeField]
	private GameObject offersAnimationTabState;

	[SerializeField]
	private GameObject skinsTabState;

	[SerializeField]
	private GameObject skinsTabLockedState;

	[SerializeField]
	[Space]
	private RectTransform layoutRectTransform;

	[SerializeField]
	private RectTransform skinsLockedRectTransform;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureSubscribe _featureSubscribe;

	private IFeatureOffers _featureOffers;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureRank _featureRank;

	private readonly List<PoolElement> _poolableElements;

	private readonly List<ShopPackElement> _packElements;

	private int _selectTab;

	private bool _isSkinsLockedRank;

	private IRankLock _skinsLockConfig;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void SetOrderCanvases(int order)
	{
	}

	public void OnCloseButtonClick()
	{
	}

	private void OnPackPurchase(string id)
	{
	}

	public void SetActivePanel(ConfigEnums.ShopTabs tabs)
	{
	}

	public void ScrollToOffer(string offerId)
	{
	}

	[AsyncStateMachine(typeof(_003CScrollToOffer_003Ed__38))]
	private UniTask ScrollToOffer(string offerId, CancellationToken token)
	{
		return default;
	}

	public void ScrollToPack(string packId)
	{
	}

	public void OnSkinsLockedTap()
	{
	}

	[IteratorStateMachine(typeof(_003CStartScrollTo_003Ed__41))]
	private IEnumerator StartScrollTo(BaseElement element)
	{
		return null;
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void UpdateWindowState()
	{
	}

	protected override void OnClose()
	{
	}

	private void GenerateTabs()
	{
	}
}
