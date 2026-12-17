using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureMoneyBox : FeatureBase, IFeatureMoneyBox, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowIncrementMoneyBoxPopUp_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isIncrease;

		public FeatureMoneyBox _003C_003E4__this;

		public IWidget widget;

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

	private IFeatureOffers _featureOffers;

	private int _increment;

	public int Amount => 0;

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public bool IsActive()
	{
		return false;
	}

	public MoneyBoxProgressData GetProgressData()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CShowIncrementMoneyBoxPopUp_003Ed__8))]
	public UniTask ShowIncrementMoneyBoxPopUp(bool isIncrease, IWidget widget)
	{
		return default;
	}

	public void ShowMoneyBoxOffer()
	{
	}

	public IEventTime GetEventTimer()
	{
		return null;
	}

	private MoneyBoxProgressData GetProgressData(IOfferConfig offerConfig)
	{
		return null;
	}

	private (IOfferConfig, IDataOfferActive) GetMoneyBoxOfferData()
	{
		return default;
	}

	private void OnMoneyBoxChanged(IEventBase e)
	{
	}
}
