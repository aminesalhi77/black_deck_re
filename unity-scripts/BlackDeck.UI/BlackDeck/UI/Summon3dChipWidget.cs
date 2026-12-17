using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class Summon3dChipWidget : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayAnimationAcceleration_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Summon3dChipWidget _003C_003E4__this;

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
	private struct _003CPlayAnimationExplosion_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Summon3dChipWidget _003C_003E4__this;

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

	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private float soundSkipFadeOutDuration;

	[SerializeField]
	private string chipEnvironmentPrefix;

	[SerializeField]
	private string defaultChip3DName;

	private (Summon3dChipEnvironment? target, Summon3dChipEnvironment? fallback) _environments;

	private Summon3dChipEnvironment _environment;

	private Quaternion _idleAnimationRotation;

	private bool? _isShow;

	public void Setup(string chip3DName)
	{
	}

	public override void ResetElement()
	{
	}

	public void Show()
	{
	}

	public void Hide()
	{
	}

	public void PlayAnimationIdle()
	{
	}

	[AsyncStateMachine(typeof(_003CPlayAnimationAcceleration_003Ed__13))]
	public UniTask PlayAnimationAcceleration(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CPlayAnimationExplosion_003Ed__14))]
	public UniTask PlayAnimationExplosion(CancellationToken token)
	{
		return default;
	}

	public void SkipAnimation()
	{
	}

	private Summon3dChipEnvironment CreateEnvironment(string chip3DName)
	{
		return null;
	}
}
