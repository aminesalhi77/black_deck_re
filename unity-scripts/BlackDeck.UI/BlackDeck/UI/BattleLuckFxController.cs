using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleLuckFxController : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CFadeIn_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLuckFxController _003C_003E4__this;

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
	private struct _003CFadeOut_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLuckFxController _003C_003E4__this;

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
	private struct _003CShowLuckAnimation_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLuckFxController _003C_003E4__this;

		public ConfigEnums.BattleTeamType teamType;

		public CancellationToken token;

		private BattleAnimationEffect _003CluckAnimator_003E5__2;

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
	private BattleAnimationEffect allyLuckAnimation;

	[SerializeField]
	private BattleAnimationEffect enemyLuckAnimation;

	[SerializeField]
	private Image fadeImage;

	[Space]
	[SerializeField]
	private float fadeSpeed;

	private readonly float _fadeDuration;

	private Tween _fadeInTween;

	private Tween _fadeOutTween;

	[AsyncStateMachine(typeof(_003CShowLuckAnimation_003Ed__7))]
	public UniTask ShowLuckAnimation(ConfigEnums.BattleTeamType teamType, CancellationToken token)
	{
		return default;
	}

	public override void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CFadeIn_003Ed__9))]
	private UniTask FadeIn()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CFadeOut_003Ed__10))]
	private UniTask FadeOut()
	{
		return default;
	}
}
