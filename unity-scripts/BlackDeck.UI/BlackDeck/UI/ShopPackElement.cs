using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ShopPackElement : PoolElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchase_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShopPackElement _003C_003E4__this;

		public int amount;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__2;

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
	private struct _003CPurchaseOnAdReward_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShopPackElement _003C_003E4__this;

		public RectTransform rectTransform;

		private CancellationToken _003Ctoken_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__2;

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
	private TMP_Text label;

	[SerializeField]
	private TMP_Text subtitle;

	[SerializeField]
	private new DownloadImage tag;

	[SerializeField]
	private TMP_Text price;

	[SerializeField]
	private ShopElementItem shopElementItem;

	[SerializeField]
	private GameObject greenButtonParent;

	[SerializeField]
	private GameObject grayButtonParent;

	[SerializeField]
	private GameObject yellowButtonParent;

	[SerializeField]
	private GameObject lockParent;

	[SerializeField]
	private GameObject fullParent;

	[SerializeField]
	private GameObject maxParent;

	[SerializeField]
	private DefaultButton buyButton;

	[SerializeField]
	private DefaultButton selfRectButton;

	[SerializeField]
	private ConditionButton conditionButton;

	[Space]
	[SerializeField]
	private TimerBarUI lockTimer;

	[SerializeField]
	private GameObject timeState;

	[SerializeField]
	private GameObject outOfStockState;

	[SerializeField]
	[Space]
	private TMP_Text lootText;

	[SerializeField]
	private GameObject refreshParent;

	[SerializeField]
	private TMP_Text refreshText;

	[SerializeField]
	private ParticleSystem particleSystem;

	[SerializeField]
	[Space]
	private AdBubbleTimerReduce adBubble;

	[SerializeField]
	private RectTransform adButtonContainer;

	[SerializeField]
	private RectTransform buyButtonsContainer;

	[SerializeField]
	private AdButtonView adButtonView;

	[SerializeField]
	private ShopPackSubscriptionIndicator subscriptionIndicator;

	[Space]
	[SerializeField]
	private CanvasGroup sale;

	[SerializeField]
	private TMP_Text saleLabel;

	[SerializeField]
	private CanvasGroup profit;

	[SerializeField]
	private TMP_Text profitLabel;

	[SerializeField]
	private GameObject notificationAlert;

	private string _packId;

	private IConfigShopPack _config;

	private ILootPackages _lootPackages;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureTimer _featureTimer;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureCardSkins _featureCardSkins;

	private DataFeatureResources _dataFeatureResources;

	private Vector3 _flyLootStartPosition;

	private int _selectTab;

	private UniTask _purchase;

	private UniTask _adRewardTask;

	private Action? _onBoughtCallback;

	private bool _isPackage;

	private bool _isGameItemView;

	private string _localizeLabel;

	private string _description;

	private bool _hasDescription;

	private IDataModelItem? _lootItem;

	private bool _showLootText;

	private bool _needShowRefresh;

	private IDataModelShopPack? _modelShopPack;

	private readonly List<ShopElementItem> _buyAnimationItems;

	private readonly List<Tween> _buyAnimsScale;

	private readonly List<Tween> _buyAnimsFade;

	public string Id => null;

	public void Setup(string packId, Action onBoughtCallback = null)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupPackage()
	{
	}

	private void SetupLoot()
	{
	}

	private void SetParticleColor(Color color)
	{
	}

	private void CheckTag()
	{
	}

	private void CheckSale(ShopPackState state)
	{
	}

	private void CheckProfit(ShopPackState state)
	{
	}

	private void RefreshInfoText()
	{
	}

	private void InitAdBubble()
	{
	}

	private void InitSubscriptionIndicator()
	{
	}

	private void UpdateUI()
	{
	}

	private void CheckLockState(ShopPackState state)
	{
	}

	public void OnAdBubbleClick()
	{
	}

	public void OnAdButtonClick()
	{
	}

	public void OnBuyButtonClick()
	{
	}

	private void Click()
	{
	}

	private void ClickWithConfirmWindow()
	{
	}

	private void ClickWithoutConfirmWindow()
	{
	}

	private void OnAdHandler(RectTransform rect)
	{
	}

	private void OnPurchaseHandler(int amount)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchase_003Ed__79))]
	private UniTask Purchase(int amount, CancellationToken token)
	{
		return default;
	}

	private void OnCompletePurchase(IReadOnlyList<IDataModelItem> loot)
	{
	}

	private void BuyAnimation()
	{
	}

	private void ShowLoot(IReadOnlyList<IDataModelItem> loots)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseOnAdReward_003Ed__83))]
	private UniTask PurchaseOnAdReward(RectTransform rectTransform)
	{
		return default;
	}

	private bool IsAdBubbleAvailable()
	{
		return false;
	}
}
