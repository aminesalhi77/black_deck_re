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

public class ProgressionOfferItem : BaseOfferPanel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseProcess_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ProgressionOfferItem _003C_003E4__this;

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

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ProgressionOfferItem _003C_003E4__this;

		public CancellationToken token;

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
	private DownloadImage background;

	[SerializeField]
	private List<OfferItem> rewards;

	[SerializeField]
	private TMP_Text claimText;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private TMP_Text lockText;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[Space]
	[SerializeField]
	private DefaultButton buyButton;

	[SerializeField]
	private DefaultButton claimButton;

	[SerializeField]
	private DefaultButton lockButton;

	private const string LoadingKey = "Windows.Offers.Loading";

	private const string FormatGem = "<sprite name=Gem> {0}";

	private const string FormatCoin = "<sprite name=Coin> {0}";

	private const string FormatLock = "<size=135%><sprite name=Lock></size> <voffset=0.12em><color=#d9d9d9>{0}</color></voffset>";

	private ProgressionOfferPanel _panel;

	private IOfferConfig _buyOfferConfig;

	private UniTask _buyOffer;

	private bool _setupRealBreak;

	public CanvasGroup CanvasGroup => null;

	public void Setup(IDataOfferActive progress, DataTypes.SourceType source, ProgressionOfferPanel panel, bool isLocked)
	{
	}

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnLockTap()
	{
	}

	public void OnBuyTap()
	{
	}

	public void Unlock()
	{
	}

	public void SetButtonsState(bool isEnabled)
	{
	}

	protected override void OnBuyCallBack(string offerId, IReadOnlyList<IDataModelItem> rewards)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseProcess_003Ed__27))]
	private UniTask PurchaseProcess(CancellationToken token)
	{
		return default;
	}

	private void ShowReward(string offerId, IReadOnlyList<IDataModelItem> rewards)
	{
	}

	[AsyncStateMachine(typeof(_003CSetupReal_003Ed__29))]
	private UniTaskVoid SetupReal(CancellationToken token)
	{
		return default;
	}

	private void SetupResource()
	{
	}

	private void SetState(bool isBuyState = false, bool isClaimState = false, bool isLockState = false)
	{
	}
}
