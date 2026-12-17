using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ConverterPanel : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAnimateTextTask_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConverterPanel _003C_003E4__this;

		public int startValue;

		public int endValue;

		private float _003CelapsedTime_003E5__2;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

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
	private TMP_Text resourceText;

	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	private TMP_Text amountText;

	[SerializeField]
	private RectTransform rect;

	[SerializeField]
	private float animationDuration;

	private ConfigEnums.ResourceType _resourceType;

	private string _stringFormat;

	private int _amount;

	private const string formatSymbol = "{0}";

	public int Amount => 0;

	public void Setup(ConfigEnums.ResourceType resourceType, int resourceAmount, string format = "{0}")
	{
	}

	public void UpdateAmount(int amount)
	{
	}

	public void OnResourceClick()
	{
	}

	public void Reset()
	{
	}

	[AsyncStateMachine(typeof(_003CAnimateTextTask_003Ed__15))]
	private UniTask AnimateTextTask(int startValue, int endValue)
	{
		return default;
	}

	private void SetAmountText(int amount)
	{
	}
}
