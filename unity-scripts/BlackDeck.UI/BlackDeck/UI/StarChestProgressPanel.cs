using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class StarChestProgressPanel : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollTo_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public int milestoneIndex;

		public StarChestProgressPanel _003C_003E4__this;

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
	protected EffectScroll scrollRect;

	[SerializeField]
	protected StarChestDynamicGrid milestonesGrid;

	[Space]
	[SerializeField]
	protected Slider progressSlider;

	private Vector2 _lastScreenSize;

	public void Setup(IReadOnlyList<IDataModelMission> missions)
	{
	}

	private void Update()
	{
	}

	public override void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CScrollTo_003Ed__7))]
	private UniTask ScrollTo(int milestoneIndex, CancellationToken token)
	{
		return default;
	}
}
