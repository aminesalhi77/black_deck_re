using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace BlackDeck.UI;

public class IconElementSelector : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public IconElementSelector _003C_003E4__this;

		public int page;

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
	private HorizontalScrollSnap scrollSnap;

	[SerializeField]
	private SwapStateButton prevButton;

	[SerializeField]
	private SwapStateButton nextButton;

	private readonly List<IconElement> _elementIcons;

	public Action OnNumberChanged;

	public int CurrentNumber => 0;

	public void Setup(bool isBack, int icon)
	{
	}

	public override void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__9))]
	private UniTask SetupAsync(int page, CancellationToken token)
	{
		return default;
	}

	public void OnScrollChanged()
	{
	}

	public void OnPrevTap()
	{
	}

	public void OnNextTap()
	{
	}
}
