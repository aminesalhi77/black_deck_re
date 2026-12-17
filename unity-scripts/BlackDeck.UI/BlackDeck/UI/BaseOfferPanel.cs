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

namespace BlackDeck.UI;

public class BaseOfferPanel : PoolElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseProcess_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseOfferPanel _003C_003E4__this;

		public CancellationToken token;

		private UniTask<PurchaseResult>.Awaiter _003C_003Eu__1;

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
	private struct _003CSetupReal_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseOfferPanel _003C_003E4__this;

		public TMP_Text priceText;

		public GameObject saleState;

		public TMP_Text oldPriceText;

		public TMP_Text saleText;

		public CancellationToken token;

		private bool _003CisSale_003E5__2;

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
	private Action m_OnCloseOffer;

	protected IFeatureOffers FeatureOffers;

	protected IFeatureIAP FeatureIAP;

	protected IDataOfferActive Progress;

	protected DataTypes.SourceType Source;

	protected IOfferConfig Config;

	protected ILocalization Localization;

	protected IUI UI;

	protected CancellationToken Token;

	private bool _setupRealBreak;

	private IOfferConfig _buyOfferConfig;

	private UniTask _buyOffer;

	private const string LoadingKey = "Windows.Offers.Loading";

	private const string FormatGem = "<sprite name=Gem> {0}";

	private const string FormatCoin = "<sprite name=Coin> {0}";

	public string OfferId => null;

	protected bool IsInStock => false;

	protected bool IsTimer => false;

	public event Action OnCloseOffer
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

	public virtual void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public virtual void Refresh()
	{
	}

	public virtual float GetHeight()
	{
		return 0f;
	}

	protected virtual void OnBuyCallBack(string offerId, IReadOnlyList<IDataModelItem> rewards)
	{
	}

	[AsyncStateMachine(typeof(_003CSetupReal_003Ed__29))]
	protected UniTask SetupReal(TMP_Text priceText, GameObject saleState, TMP_Text saleText, TMP_Text oldPriceText, CancellationToken token)
	{
		return default;
	}

	protected void SetupResource(TMP_Text priceText, GameObject saleState, TMP_Text saleText, TMP_Text oldPriceText)
	{
	}

	protected void BuyOffer()
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseProcess_003Ed__32))]
	private UniTask PurchaseProcess(CancellationToken token)
	{
		return default;
	}

	private void PreBuy()
	{
	}

	private void ShowReward(string offerId, IReadOnlyList<IDataModelItem>? rewards)
	{
	}
}
