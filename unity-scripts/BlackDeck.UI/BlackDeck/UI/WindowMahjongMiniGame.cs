using System;
using System.Collections;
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

public class WindowMahjongMiniGame : BaseWindowWithData<WindowDataMiniGame>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public Sequence moveInAttack;

		public Sequence moveOutAttack;

		internal bool _003CProcessAttack_003Eb__0()
		{
			return false;
		}

		internal bool _003CProcessAttack_003Eb__1()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetOpenCardLog_003Ed__42 : IEnumerable<MahjongLogs.MahjongLogCard>, IEnumerable, IEnumerator<MahjongLogs.MahjongLogCard>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private MahjongLogs.MahjongLogCard _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public WindowMahjongMiniGame _003C_003E4__this;

		private CardMahjong excludeCard;

		public CardMahjong _003C_003E3__excludeCard;

		private int _003Ci_003E5__2;

		MahjongLogs.MahjongLogCard IEnumerator<MahjongLogs.MahjongLogCard>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetOpenCardLog_003Ed__42(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<MahjongLogs.MahjongLogCard> IEnumerable<MahjongLogs.MahjongLogCard>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProcessAttack_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowMahjongMiniGame _003C_003E4__this;

		public CardMiniGame attackCard;

		public CardMahjong defenceCard;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass34_0 _003C_003E8__1;

		private Vector3 _003CbaseAttackPos_003E5__2;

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
	private struct _003CProcessAttackEnd_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowMahjongMiniGame _003C_003E4__this;

		public CardMiniGame attackCard;

		public CardMahjong defenceCard;

		public CancellationToken token;

		private int _003CstartPower_003E5__2;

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
	private struct _003CProcessBoost_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowMahjongMiniGame _003C_003E4__this;

		public CardMahjong boostCard;

		public CancellationToken token;

		private Transform _003Cparent_003E5__2;

		private int _003CstartPower_003E5__3;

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
	private struct _003CProcessDeal_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowMahjongMiniGame _003C_003E4__this;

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
	private struct _003CProcessDefeat_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowMahjongMiniGame _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProcessWin_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WindowMahjongMiniGame _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private IReadOnlyList<IDataModelItem> _003Creward_003E5__2;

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

	private readonly MahjongLogs _mahjongLogs;

	[SerializeField]
	private RectTransform forwardLayer;

	[SerializeField]
	private CanvasGroup infoPanel;

	[SerializeField]
	private CardMiniGame allyCard;

	[SerializeField]
	private CardMiniGame bossCard;

	[SerializeField]
	private CardMahjong[] cards;

	[SerializeField]
	private RectTransform infoPanelLabel;

	private CardMahjong _selectedCard;

	private IFeatureMiniGames _featureMiniGames;

	private IFeatureLogin _featureLogin;

	private Vector3 _startMainRectLocalPosition;

	private Vector3 _startAllyCardLocalPosition;

	private Tween _infoPanelTween;

	private readonly List<Tween> _animations;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	private bool IsBlockClickActive { get; set; }

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void OnClose()
	{
	}

	public override void OnBack()
	{
	}

	private void OnBossCardClick(CardMiniGame boss)
	{
	}

	private void StartGame()
	{
	}

	private void FlipCards()
	{
	}

	private void AllyCardClickHandler(CardMiniGame card)
	{
	}

	private void CardClickHandler(CardMahjong cardMahjong)
	{
	}

	[AsyncStateMachine(typeof(_003CProcessDeal_003Ed__30))]
	private UniTask ProcessDeal(CancellationToken token)
	{
		return default;
	}

	private void AppendDealTween(Sequence sequence, CardMiniGame card)
	{
	}

	[AsyncStateMachine(typeof(_003CProcessBoost_003Ed__32))]
	private UniTask ProcessBoost(CardMahjong boostCard, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessWin_003Ed__33))]
	private UniTask ProcessWin(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessAttack_003Ed__34))]
	private UniTask ProcessAttack(CardMiniGame attackCard, CardMahjong defenceCard, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessAttackEnd_003Ed__35))]
	private UniTask ProcessAttackEnd(CardMiniGame attackCard, CardMahjong defenceCard, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessDefeat_003Ed__36))]
	private UniTask ProcessDefeat(CancellationToken token)
	{
		return default;
	}

	private void HideInfoPanel(bool force = false)
	{
	}

	private void ShowInfoPanel(bool force = false)
	{
	}

	private void SelectCard(CardMahjong card)
	{
	}

	private void ResetSelect()
	{
	}

	private bool CanWin(CardMiniGame attackCard, CardMiniGame enemyCard)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CGetOpenCardLog_003Ed__42))]
	private IEnumerable<MahjongLogs.MahjongLogCard> GetOpenCardLog(CardMahjong excludeCard = null)
	{
		return null;
	}

	private MahjongLogs.MahjongLogCard GetSelectCardLog(CardMahjong card)
	{
		return null;
	}

	private void ShakeInfoPanel()
	{
	}

	private void AddAnimation(Tween tween)
	{
	}
}
