using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Features;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using TapjoyUnity;

namespace BlackDeck.Feature;

[UsedImplicitly]
public sealed class FeatureOfferwall : FeatureBase, IFeatureOfferwall, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public FeatureOfferwall _003C_003E4__this;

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
	private struct _003CLoop_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureOfferwall _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<List<Offerwall>>.Awaiter _003C_003Eu__2;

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
	private struct _003CReceive_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<Offerwall> offerwalls;

		public FeatureOfferwall _003C_003E4__this;

		public int delay;

		private float _003Crate_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private List<Offerwall>.Enumerator _003C_003E7__wrap2;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultOfferwallLoot>>.Awaiter _003C_003Eu__3;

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
	private struct _003CRequest_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<Offerwall>> _003C_003Et__builder;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultOfferwallGet>>.Awaiter _003C_003Eu__1;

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

	private Dictionary<string, TJPlacement> _placements;

	private IFeatureMail _featureMail;

	private IFeatureApplication _featureApplication;

	private IFeatureBattle _featureBattle;

	public bool IsConnected { get; private set; }

	private List<string> PlacementsId => null;

	private string Key => null;

	private int Exchange => 0;

	private string CurrencyId => null;

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__16))]
	public void Initialize()
	{
	}

	public override void OnDispose()
	{
	}

	private void Connect()
	{
	}

	private void TapjoyOnOnGetCurrencyBalanceResponse(string currencyName, int balance)
	{
	}

	private void TapjoyOnOnSpendCurrencyResponse(string currencyName, int balance)
	{
	}

	private void TapjoyOnOnAwardCurrencyResponseFailure(string errorMessage)
	{
	}

	private void TapjoyOnOnAwardCurrencyResponse(string currencyName, int balance)
	{
	}

	private void TapjoyOnOnEarnedCurrency(string currencyName, int amount)
	{
	}

	public void Open(string source, string placementId)
	{
	}

	public void Resume()
	{
	}

	public void ShowRewardInfoPopUp()
	{
	}

	[AsyncStateMachine(typeof(_003CReceive_003Ed__27))]
	private UniTask Receive(List<Offerwall> offerwalls, int delay = 0)
	{
		return default;
	}

	private void PlacementPurchaseRequest(TJPlacement placement, TJActionRequest request, string productId)
	{
	}

	private void PlacementContentDismiss(TJPlacement placement)
	{
	}

	private void PlacementContentShow(TJPlacement placement)
	{
	}

	private void PlacementContentReady(TJPlacement placement)
	{
	}

	private void PlacementRequestFailure(TJPlacement placement, string error)
	{
	}

	private void PlacementRequestSuccess(TJPlacement placement)
	{
	}

	private void PlacementOnRewardRequest(TJPlacement placement, TJActionRequest request, string itemId, int quantity)
	{
	}

	private void TapjoyOnOnConnectFailed(int code, string message)
	{
	}

	private void TapjoyOnOnConnectSuccess()
	{
	}

	[AsyncStateMachine(typeof(_003CRequest_003Ed__37))]
	private UniTask<List<Offerwall>> Request()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoop_003Ed__38))]
	private UniTask Loop()
	{
		return default;
	}
}
