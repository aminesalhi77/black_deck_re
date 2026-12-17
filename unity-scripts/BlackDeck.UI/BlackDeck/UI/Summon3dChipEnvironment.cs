using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

internal class Summon3dChipEnvironment : PoolElement
{
	public enum AnimationState
	{
		Idle = 0,
		Acceleration = 1,
		Explosion = 2,
		Fade = 3
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CFadeOutAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AudioSource audioSource;

		public float duration;

		public CancellationToken token;

		private float _003CstartVolume_003E5__2;

		private float _003Ctime_003E5__3;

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
	private struct _003CPlayAnimationAcceleration_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Summon3dChipEnvironment _003C_003E4__this;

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
	private struct _003CPlayAnimationExplosion_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Summon3dChipEnvironment _003C_003E4__this;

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
	private struct _003CWaitForAnimationEnd_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public Animator animator;

		public int stateNameHash;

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
	private struct _003CWaitForAnimationStart_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public Animator animator;

		public int stateNameHash;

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
	private Transform chipTransform;

	[SerializeField]
	private Animator chipAnimator;

	[SerializeField]
	private ParticlePlay idleVfx;

	[SerializeField]
	private ParticlePlay spawnVfx;

	[SerializeField]
	private ParticlePlay explosionVfx;

	[SerializeField]
	private float speed;

	private AnimationState _animationState;

	private AudioSource? _audioSource;

	private static readonly int IdleAnimationHash;

	private static readonly int AccelerationAnimation;

	private static readonly int ExplosionAnimation;

	private static readonly int StartAnimation;

	public AnimationState State => AnimationState.Idle;

	public Quaternion AnimationRotation => default;

	public override void ResetElement()
	{
	}

	public void PlayAnimationIdle(Quaternion animationRotation)
	{
	}

	[AsyncStateMachine(typeof(_003CPlayAnimationAcceleration_003Ed__19))]
	public UniTask PlayAnimationAcceleration(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CPlayAnimationExplosion_003Ed__20))]
	public UniTask PlayAnimationExplosion(CancellationToken token)
	{
		return default;
	}

	public void EndAnimation(float soundSkipFadeOutDuration)
	{
	}

	[AsyncStateMachine(typeof(_003CWaitForAnimationStart_003Ed__22))]
	private static UniTask WaitForAnimationStart(Animator animator, int stateNameHash, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitForAnimationEnd_003Ed__23))]
	private static UniTask WaitForAnimationEnd(Animator animator, int stateNameHash, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CFadeOutAsync_003Ed__24))]
	private static UniTask FadeOutAsync(AudioSource audioSource, float duration, CancellationToken token)
	{
		return default;
	}

	private void Update()
	{
	}
}
