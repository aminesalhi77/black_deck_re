using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

internal sealed class ArenaPanelLeaders : ArenaPanel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateLeaderboardAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArenaPanelLeaders _003C_003E4__this;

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
	private ArenaEnemyLeaderDynamicGrid leaderDynamicGrid;

	private IFeatureArena _featureArena;

	private IFeatureGuilds _featureGuilds;

	private IReadOnlyList<IDataModelArenaPlayer> _leaderboards;

	public override void OnCreate()
	{
	}

	public override void OnOpen(ITabInfoPayload payload)
	{
	}

	private void UpdateLeaderboard()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateLeaderboardAsync_003Ed__7))]
	private UniTask UpdateLeaderboardAsync(CancellationToken token)
	{
		return default;
	}

	public override void ResetElement()
	{
	}

	public override void OnRefresh()
	{
	}

	private void UpdateArenaPlayer(IDataModelArenaPlayer arenaPlayer)
	{
	}
}
