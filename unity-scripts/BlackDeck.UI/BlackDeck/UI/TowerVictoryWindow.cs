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

public class TowerVictoryWindow : VictoryDefeatWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CContinue_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public TowerVictoryWindow _003C_003E4__this;

		public CancellationToken token;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProgressBarAnimation_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerVictoryWindow _003C_003E4__this;

		private int _003Citerations_003E5__2;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitContinue_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public TowerVictoryWindow _003C_003E4__this;

		public CancellationToken token;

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

	[Header("Additional fields")]
	[Space]
	[SerializeField]
	private TMP_Text continueButtonText;

	[SerializeField]
	[Space]
	private TMP_Text startIndexText;

	[SerializeField]
	private TMP_Text finishIndexText;

	[SerializeField]
	[Space]
	private RectTransform arrowTransform;

	[SerializeField]
	private TMP_Text floorText;

	[SerializeField]
	private GameObject newBestGameObject;

	[Space]
	[SerializeField]
	private List<ScaleSwapImageAnimation> dots;

	private IFeatureResources _featureResources;

	private IFeatureBattle _featureBattle;

	private IFeatureTower _featureTower;

	private bool _close;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnBack()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected virtual void OnContinueButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CContinue_003Ed__17))]
	private UniTaskVoid Continue(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitContinue_003Ed__18))]
	private UniTaskVoid WaitContinue(CancellationToken token)
	{
		return default;
	}

	protected override void AnimationStage7()
	{
	}

	[AsyncStateMachine(typeof(_003CProgressBarAnimation_003Ed__20))]
	private UniTask ProgressBarAnimation()
	{
		return default;
	}

	private void SetDot(int index)
	{
	}

	protected override void ResetWindow()
	{
	}
}
