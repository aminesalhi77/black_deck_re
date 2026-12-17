using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Analytics;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck.UI;

public class OfferPopUp : BaseWindowWithData<OfferPopUpWindowData>, IAnalyticsWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CFullCloseFlashOfferWarningCallback_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public OfferPopUp _003C_003E4__this;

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
	private OfferDynamicPanel offerDynamicPanel;

	private IOfferConfig _config;

	private IFeatureOffers _featureOffers;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public string? OfferId => null;

	IReadOnlyDictionary<string, object> IAnalyticsWindow.ScreenShowAnalytics => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	[AsyncStateMachine(typeof(_003CFullCloseFlashOfferWarningCallback_003Ed__11))]
	private void FullCloseFlashOfferWarningCallback()
	{
	}

	private void OnCloseOffer()
	{
	}
}
