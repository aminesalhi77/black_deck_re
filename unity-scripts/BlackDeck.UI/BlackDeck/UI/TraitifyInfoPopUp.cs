using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TraitifyInfoPopUp : BaseWindowWithData<TraitifyInfoPopUpData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public TraitifyInfoPopUp _003C_003E4__this;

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

	[SerializeField]
	[Space]
	private TMP_Text labelText;

	[SerializeField]
	[Space]
	private TraitifyInfoPopUpDynamicGrid traitifyInfoPopUpDynamicGrid;

	[Space]
	[SerializeField]
	private EffectScroll scroll;

	private readonly List<TraitifyInfoPopUpDynamicController> _controllers;

	private const int EXTRA_GRID_VERTICAL_PADDING = 25;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetupDynamicControllers()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__10))]
	private UniTask SetupAsync(int panelIndex, CancellationToken token)
	{
		return default;
	}
}
