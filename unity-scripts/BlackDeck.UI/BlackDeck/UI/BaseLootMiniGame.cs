using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class BaseLootMiniGame : PoolElement, ITutorialDataMiniGame
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayDeathFX_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseLootMiniGame _003C_003E4__this;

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

	[Header("Base")]
	[SerializeField]
	private DownloadImage _image;

	[SerializeField]
	protected CanvasGroup _rootPanel;

	[SerializeField]
	private DefaultButton _button;

	[SerializeField]
	private ParticlePlay _deathParticles;

	protected IConfigLootMiniGame _config;

	private Tween rootPanelFadeTween;

	private Tween rootPanelScaleTween;

	private Vector2 _startAnchorMin;

	private Vector2 _startAnchorMax;

	private Vector3 _startRootPanelLocalPosition;

	private Quaternion _startRootPanelQuaternion;

	private Vector3 _startRootPanelLocalScale;

	private float _startRootPanelAlpha;

	private Action<BaseLootMiniGame> _onClick;

	public RectTransform RectTransform { get; private set; }

	public Action OnHide { get; set; }

	public string TransformationImage => null;

	public IConfigLootFactorMiniGame LootFactor => null;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigLootMiniGame config, Action<BaseLootMiniGame> onClick)
	{
	}

	protected virtual void SetupConfig()
	{
	}

	public override void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CPlayDeathFX_003Ed__30))]
	public UniTask PlayDeathFX(CancellationToken token)
	{
		return default;
	}

	public void Hide()
	{
	}

	private void ClickHandler()
	{
	}
}
