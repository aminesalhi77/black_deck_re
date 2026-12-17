using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class XPBoostPopUp : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchase_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public XPBoostPopUp _003C_003E4__this;

		public CancellationToken token;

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

	[SerializeField]
	private TextMeshProUGUI _descriptionText;

	[SerializeField]
	private TextMeshProUGUI _buyButtonText;

	[SerializeField]
	private TextMeshProUGUI _xpBoostStateText;

	[SerializeField]
	private TextMeshProUGUI _timerText;

	[SerializeField]
	private TimerBarUI _timer;

	[SerializeField]
	private GameObject _timerPanel;

	[SerializeField]
	private DefaultButton _buyButton;

	private IXPBoostFeature _xpBoostFeature;

	private IFeatureTimer _featureTimer;

	private IFeatureShopPacks _featureShopPacks;

	private const string _packId = "XPBoost_1Day";

	private UniTask _purchaseTask;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void StateChangedHandler(bool isActive)
	{
	}

	private void TimerUpdatedHandler()
	{
	}

	private void BuyXPBoostOnClick()
	{
	}

	[AsyncStateMachine(typeof(_003CPurchase_003Ed__20))]
	private UniTask Purchase(CancellationToken token)
	{
		return default;
	}

	private void OnCompletePurchase()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void OnResourceChanged(IEventBase eventBase)
	{
	}

	private void UpdatePrice()
	{
	}
}
