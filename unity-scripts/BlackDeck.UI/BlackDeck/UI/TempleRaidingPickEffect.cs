using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class TempleRaidingPickEffect : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlay_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TempleRaidingPickEffect _003C_003E4__this;

		public TempleRaidingCell cell;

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

	private static readonly int PlayTrigger;

	[SerializeField]
	private Animator pickaxeAnimation;

	[SerializeField]
	private Animator cellDestroyAnimation;

	private bool _inProgress;

	[AsyncStateMachine(typeof(_003CPlay_003Ed__4))]
	public UniTask Play(TempleRaidingCell cell)
	{
		return default;
	}

	private void OnDisable()
	{
	}
}
