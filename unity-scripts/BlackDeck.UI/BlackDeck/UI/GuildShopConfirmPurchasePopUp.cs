using System;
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

public class GuildShopConfirmPurchasePopUp : BaseWindowWithData<GuildShopItemWindowData>, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseAsync_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildShopConfirmPurchasePopUp _003C_003E4__this;

		public CancellationToken token;

		public Action claimedCallback;

		private UniTask<System.Collections.Generic.IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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

	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private GameItemLabel label;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text resetTimerText;

	[SerializeField]
	[Space]
	private GameItem gameItem;

	[SerializeField]
	[Space]
	private GameObject glowParticleObject;

	[SerializeField]
	private ParticleSystem glowParticleSystem;

	[Space]
	[SerializeField]
	private GameObject buyButtonState;

	[SerializeField]
	private GameObject claimFreeButtonState;

	[SerializeField]
	private GameObject levelLockButtonState;

	[SerializeField]
	private GameObject limitLockButtonState;

	[SerializeField]
	private RectTransform levelLockButtonRect;

	[Space]
	[SerializeField]
	private GameObject itemInfoButtonState;

	[SerializeField]
	private RectTransform itemInfoButtonRect;

	[SerializeField]
	private RectTransform itemInfoButtonRectCardShard;

	[SerializeField]
	private RectTransform itemInfoButtonRectCardSkin;

	[SerializeField]
	[Space]
	private GameObject sliderPanel;

	[SerializeField]
	private Slider slider;

	[SerializeField]
	private TMP_Text sliderText;

	[SerializeField]
	private SwapStateButton sliderMinusButton;

	[SerializeField]
	private SwapStateButton sliderPlusButton;

	[SerializeField]
	private SwapStateButton sliderMaxButton;

	[SerializeField]
	[Space]
	private GameObject cardSkinButton;

	private IFeatureGuilds _featureGuilds;

	private IFeatureMail _featureMail;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureTimer _featureTimer;

	private IFeatureRewards _featureRewards;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardSkins _featureCardSkins;

	private UniTask _purchaseTask;

	private int _sliderMinValue;

	private int _sliderMaxValue;

	private int _sliderCurrentValue;

	private int _totalPrice;

	private const string PriceFormat = "<sprite name={0}> {1}";

	private const string LocalizeWindowsKey = "Windows.Guilds.GuildShop.";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	public void OnSliderMinusTap()
	{
	}

	public void OnSliderPlusTap()
	{
	}

	public void OnSliderMaxTap()
	{
	}

	public void OnUpdateSlider()
	{
	}

	public void PurchaseOnClick()
	{
	}

	public void LockOnClick()
	{
	}

	public void InfoOnClick()
	{
	}

	public void ShowCardSkinTooltip()
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseAsync_003Ed__53))]
	private UniTask PurchaseAsync(CancellationToken token, Action? claimedCallback = null)
	{
		return default;
	}

	private void ClaimLootCallback()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void UpdatePrice()
	{
	}

	private void SetupItemInfo(RectTransform newRectPosition)
	{
	}
}
