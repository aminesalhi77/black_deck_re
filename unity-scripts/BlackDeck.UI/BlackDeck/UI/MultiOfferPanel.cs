using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class MultiOfferPanel : BaseOfferPanel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnSelectAttributesTapAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int factionIndex;

		public int attackTypeIndex;

		public CancellationToken token;

		public MultiOfferPanel _003C_003E4__this;

		private UniTask<ChangeMultiSelectIndexRequest>.Awaiter _003C_003Eu__1;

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
	private new Action m_OnCloseOffer;

	[SerializeField]
	private OfferPanel offerPanel;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private GameObject inStockState;

	[SerializeField]
	private TMP_Text inStockText;

	private ConfigEnums.FractionType _fractionType;

	private IEventTime _eventTime;

	private SelectAttributesPopUp _selectAttributesPopUp;

	private IFeatureTimer _featureTimer;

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

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	private void ResetSelectAttributesPopUp()
	{
	}

	public override void Refresh()
	{
	}

	public void OnPurchaseTap()
	{
	}

	private void UpdateTimer()
	{
	}

	private void UpdateInfo()
	{
	}

	private void OnSelectAttributesTap(int attackTypeIndex, int factionIndex)
	{
	}

	[AsyncStateMachine(typeof(_003COnSelectAttributesTapAsync_003Ed__20))]
	private UniTask OnSelectAttributesTapAsync(int attackTypeIndex, int factionIndex, CancellationToken token)
	{
		return default;
	}
}
