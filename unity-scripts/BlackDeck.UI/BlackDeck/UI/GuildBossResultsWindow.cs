using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossResultsWindow : VictoryDefeatWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public GuildBossResultsWindow _003C_003E4__this;

		public CancellationToken token;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnContinueTapAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildBossResultsWindow _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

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
	private struct _003CWaitHide_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildBossResultsWindow _003C_003E4__this;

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
	private DownloadImage backgroundImage;

	[SerializeField]
	private GuildBossDifficulty guildBossDifficulty;

	[SerializeField]
	private GuildBossPanel bossPanel;

	[SerializeField]
	private GuildBossProgressPanel progressPanel;

	[SerializeField]
	private CardUIUpgradeAfterBattleContainer cardUIUpgradeAfterBattleContainer;

	[SerializeField]
	private XPBoostMapButton xpBoostButton;

	[SerializeField]
	private TMP_Text damageText;

	[SerializeField]
	private GameObject killedState;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnContinueTap()
	{
	}

	[AsyncStateMachine(typeof(_003COnContinueTapAsync_003Ed__11))]
	private UniTask OnContinueTapAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitHide_003Ed__12))]
	private UniTask WaitHide(CancellationToken token)
	{
		return default;
	}
}
