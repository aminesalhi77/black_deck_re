using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class CardSkinLevelsInfoPopUp : BaseWindowWithData<CardSkinLevelsInfoPopUpWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public CardSkinLevelsInfoPopUp _003C_003E4__this;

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
	private CardSkinLevelsInfoDynamicGrid grid;

	[Space]
	[SerializeField]
	private EffectScroll scroll;

	private IFeatureCardSkins _featureCardSkins;

	private readonly List<CardSkinLevelInfoDynamicController> _controllers;

	private const int ExtraGridVerticalPadding = 25;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void PrepareDynamicControllers()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__11))]
	private UniTask SetupAsync(int panelIndex, CancellationToken token)
	{
		return default;
	}
}
