using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardMiniGame : PoolElement, ITutorialDataMiniGame
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CMoveToCenter_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardMiniGame _003C_003E4__this;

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
	private struct _003CPlayDeathFX_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardMiniGame _003C_003E4__this;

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
	private struct _003CPlayDissolveFX_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardMiniGame _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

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
	private struct _003CPlayTransformation_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardMiniGame _003C_003E4__this;

		public string targetImage;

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
	private struct _003CShowDamage_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardMiniGame _003C_003E4__this;

		public int damage;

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
	private struct _003CUpdatePower_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardMiniGame _003C_003E4__this;

		public LootFactorType factorType;

		public int factorValue;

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
	[Header("Controller")]
	private DownloadImage _cardImage;

	[SerializeField]
	private CanvasGroup _rootPanel;

	[SerializeField]
	private TextMeshProUGUI _powerText;

	[SerializeField]
	private CanvasGroup _takeDamagePanel;

	[SerializeField]
	private TextMeshProUGUI _takeDamageText;

	[SerializeField]
	private CanvasGroup _skullPanel;

	[SerializeField]
	private CanvasGroup _lightPanel;

	[SerializeField]
	private CanvasGroup _borderPanel;

	[SerializeField]
	private CanvasGroup _infoPanel;

	[SerializeField]
	private DefaultButton _button;

	[Header("Effects")]
	[SerializeField]
	private ParticlePlay _damageParticles;

	[SerializeField]
	private ParticlePlay _deathParticles;

	[SerializeField]
	private ParticlePlay _transformationParticles;

	[SerializeField]
	private ParticlePlay _boostParticles;

	[SerializeField]
	private ParticlePlay _deBoostParticles;

	private IConfigCardMiniGame _config;

	private int _power;

	private Material _imageMaterial;

	private Tween _skullTween;

	private Tween _lightTween;

	private Tween _imageMaterialTween;

	private Tween rootPanelFadeTween;

	private Tween rootPanelMoveYTween;

	private Vector2 _startAnchorMin;

	private Vector2 _startAnchorMax;

	private Vector2 _startSizeDelta;

	private Vector2 _startLocalScale;

	private Quaternion _startQuaternion;

	private float _startRootPanelAlpha;

	private Vector2 _startRootPanelPosition;

	private float _startLightPanelAlpha;

	private float _startTakeDamagePanelAlpha;

	private Vector2 _startTakeDamagePanelLocalScale;

	private readonly int _effectAmount;

	private const float SELECT_SPEED = 10f;

	private Action<CardMiniGame> _onClick;

	public Action OnHide { get; set; }

	private string CardImage
	{
		set
		{
		}
	}

	public IConfigCardMiniGame Config => null;

	public int Power
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public bool IsLightActive
	{
		set
		{
		}
	}

	public bool IsLightActiveAnimate
	{
		set
		{
		}
	}

	public bool IsSkullActive
	{
		set
		{
		}
	}

	public bool IsSkullActiveAnimate
	{
		set
		{
		}
	}

	private bool IsGrayScale
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsGrayScaleAnimate
	{
		set
		{
		}
	}

	public IEnumerable<IConfigLootMiniGame> Loots => null;

	public bool IsEnemy { get; private set; }

	public override void OnCreate()
	{
	}

	public void Setup(IConfigCardMiniGame config, ConfigEnums.BattleTeamType teamType, Action<CardMiniGame> onClick = null)
	{
	}

	public override void ResetElement()
	{
	}

	public void Reset()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdatePower_003Ed__70))]
	public UniTask UpdatePower(LootFactorType factorType, int factorValue, CancellationToken token)
	{
		return default;
	}

	public UniTask UpdatePower(IConfigLootFactorMiniGame factor, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowDamage_003Ed__72))]
	public UniTask ShowDamage(int damage, CancellationToken token)
	{
		return default;
	}

	public void PlayDamageFX()
	{
	}

	public void Hide()
	{
	}

	[AsyncStateMachine(typeof(_003CPlayDeathFX_003Ed__75))]
	public UniTask PlayDeathFX(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CPlayTransformation_003Ed__76))]
	public UniTask PlayTransformation(string targetImage, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CMoveToCenter_003Ed__77))]
	public UniTask MoveToCenter(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CPlayDissolveFX_003Ed__78))]
	public UniTask PlayDissolveFX()
	{
		return default;
	}

	private void SetupFromConfig()
	{
	}

	private void ClickHandler()
	{
	}
}
