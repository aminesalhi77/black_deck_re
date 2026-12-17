using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

[RequireComponent(typeof(RectTransform))]
public class ParticlePlay : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayAllAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ParticlePlay _003C_003E4__this;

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
	[Header("FX")]
	private List<ParticleSystem> particleFX;

	[SerializeField]
	[Header("Disable")]
	private bool disable;

	[SerializeField]
	private float disableTime;

	[Header("Destroy")]
	[SerializeField]
	private bool destroy;

	[SerializeField]
	private float destroyTime;

	private RectTransform _rectTransform;

	private readonly List<Action> _onDisable;

	private readonly List<Action> _onDestroy;

	private int _playCount;

	private bool _isInitialized;

	private List<float> _speedParticleFX;

	private List<ParticleSystem.MainModule> _moduleParticleFX;

	public RectTransform RectTransform
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public float DisableTime => 0f;

	public float DestroyTime => 0f;

	public IReadOnlyList<ParticleSystem> Particles => null;

	private void Initialization()
	{
	}

	public void PlayAll(Action onDisable = null, Action onDestroy = null)
	{
	}

	[AsyncStateMachine(typeof(_003CPlayAllAsync_003Ed__23))]
	public UniTask PlayAllAsync(CancellationToken token)
	{
		return default;
	}

	public void StopAll(bool isClear = true)
	{
	}

	public void SetSpeedMultiply(float speedMultiply)
	{
	}

	public void Disable(float delay = 0f)
	{
	}

	public void Destroy()
	{
	}
}
