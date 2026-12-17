using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DoubleOfferPanel : BaseOfferPanel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateLayout_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DoubleOfferPanel _003C_003E4__this;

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
	private new Action m_OnCloseOffer;

	[SerializeField]
	private OfferPanel offerFirst;

	[SerializeField]
	private OfferPanel offerSecond;

	[SerializeField]
	private DownloadImage offerFirstImage;

	[SerializeField]
	private DownloadImage offerSecondImage;

	[SerializeField]
	private GameObject separator;

	[SerializeField]
	private MonoBehaviour[] layoutComponents;

	[Space]
	[SerializeField]
	private TMP_Text titleLabel;

	[SerializeField]
	private TMP_Text subtitleLabel;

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

	private void InitOfferPanel(OfferPanel offerPanel, DownloadImage image, IDataOfferActive data, DataTypes.SourceType source)
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateLayout_003Ed__14))]
	private UniTask UpdateLayout()
	{
		return default;
	}
}
