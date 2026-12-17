using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TransitionConverterTooltipItem : PoolElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResourceConverterRequest request;

		public IConfigConverterItem converterItem;

		public TransitionConverterTooltipItem _003C_003E4__this;

		private UniTask<ResourceConverterRequest>.Awaiter _003C_003Eu__1;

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
	private TMP_Text titleText;

	[SerializeField]
	private DownloadImage resourceIamge;

	[SerializeField]
	private TMP_Text amountText;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private RectTransform buttonRect;

	private IConfigConverterItem _converterItem;

	private UniTask _convertTask;

	public void OnButtonClick()
	{
	}

	public void Setup(IConfigConverterItem converterItem)
	{
	}

	public override void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CSendRequest_003Ed__10))]
	private UniTask SendRequest(ResourceConverterRequest request, IConfigConverterItem converterItem)
	{
		return default;
	}
}
