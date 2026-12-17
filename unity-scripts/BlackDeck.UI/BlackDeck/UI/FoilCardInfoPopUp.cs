using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class FoilCardInfoPopUp : BaseWindowWithData<FoilWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public FoilCardInfoPopUp _003C_003E4__this;

		public int panelIndex;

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

	[Space]
	[SerializeField]
	private FoilCardInfoPopUpDynamicGrid foilCardInfoPopUpDynamicGrid;

	[Space]
	[SerializeField]
	private EffectScroll scroll;

	private readonly List<FoilCardInfoPopUpDynamicController> _controllers;

	private readonly int _extraGridVerticalPadding;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void PrepareDynamicControllers()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__9))]
	private UniTask SetupAsync(int panelIndex, CancellationToken token)
	{
		return default;
	}
}
