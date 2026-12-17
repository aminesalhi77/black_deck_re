using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class CloudsController : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayCircleAnim_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CloudsController _003C_003E4__this;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private float minSpeed;

	[SerializeField]
	private float maxSpeed;

	[SerializeField]
	[Space]
	private float minStartDelay;

	[SerializeField]
	private float maxStartDelay;

	[SerializeField]
	[Space]
	private float minScale;

	[SerializeField]
	private float maxScale;

	[SerializeField]
	[Space]
	private int moveLines;

	private readonly List<Tween> _tweens;

	private readonly List<CloudElement> _clouds;

	private readonly List<float> _moveLinesPool;

	private readonly IGameRandom _random;

	private bool _isActive;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public override void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CPlayCircleAnim_003Ed__15))]
	private UniTask PlayCircleAnim(CancellationToken token)
	{
		return default;
	}

	private void Prewarm()
	{
	}

	private Tween CreateMoveTween(CloudElement cloud)
	{
		return null;
	}

	private float GetRandomY()
	{
		return 0f;
	}

	private void CloudAnimComplete(CloudElement cloud, Tween tween)
	{
	}
}
