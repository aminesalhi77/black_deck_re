using System;
using System.Collections.Generic;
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

public class BattleStepMiniGame : PoolElement
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public Sequence showSequence;

		internal bool _003CShowCommonLoot_003Eb__0()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHideCommonLoot_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseLootMiniGame selectedLoot;

		public BattleStepMiniGame _003C_003E4__this;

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
	private struct _003CSetupEnemiesAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public BattleStepMiniGame _003C_003E4__this;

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
	private struct _003CShowCommonLoot_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleStepMiniGame _003C_003E4__this;

		public IEnumerable<IConfigLootMiniGame> lootConfigs;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		public Vector3 startPosition;

		public bool isTutorial;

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
	private LayoutGroup _enemyPanel;

	[SerializeField]
	private GameObject _lootPanel;

	[SerializeField]
	private LayoutGroup _baseLootRoot;

	private bool _isTutorial;

	private readonly List<BoostLootMiniGame> _commonLoot;

	private readonly List<CardMiniGame> _enemies;

	private readonly List<TutorialFingerMiniGame> _fingers;

	private Tween _animation;

	private Action<CardMiniGame> _onCardClick;

	private Action<BaseLootMiniGame> _onCommonLootClick;

	public float Height => 0f;

	public bool IsOneEnemy => false;

	public CardMiniGame LastEnemy => null;

	public void SetupEnemies(IConfigStepMiniGame step, bool isTutorial, Action<CardMiniGame> onCardClick, Action<BaseLootMiniGame> onCommonLootClick)
	{
	}

	[AsyncStateMachine(typeof(_003CSetupEnemiesAsync_003Ed__17))]
	private UniTaskVoid SetupEnemiesAsync(CancellationToken token)
	{
		return default;
	}

	public override void ResetElement()
	{
	}

	public void GrayScaleEnemiesExcept(CardMiniGame exceptCard)
	{
	}

	public void PlayDeathAllEnemies()
	{
	}

	[AsyncStateMachine(typeof(_003CShowCommonLoot_003Ed__21))]
	public UniTask ShowCommonLoot(IEnumerable<IConfigLootMiniGame> lootConfigs, Vector3 startPosition, bool isTutorial, CancellationToken token)
	{
		return default;
	}

	private void SetupFingerTutorial(IEnumerable<ITutorialDataMiniGame> datas)
	{
	}

	[AsyncStateMachine(typeof(_003CHideCommonLoot_003Ed__23))]
	public UniTask HideCommonLoot(BaseLootMiniGame selectedLoot, CancellationToken token)
	{
		return default;
	}

	private void CommonLootClickHandler(BaseLootMiniGame baseLoot)
	{
	}

	private void CardClickHandler(CardMiniGame card)
	{
	}
}
