using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarBattleLogState : GuildWarBaseState
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COpenDefenseOffenseWindow_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBattleLogState _003C_003E4__this;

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
	private GuildIconName myGuildIconName;

	[SerializeField]
	private GuildIconName enemyGuildIconName;

	[SerializeField]
	private TMP_Text myPointsText;

	[SerializeField]
	private TMP_Text enemyPointsText;

	[SerializeField]
	private GuildWarProgressPanel progressPanel;

	[SerializeField]
	private ChampionLabel championLabel;

	[SerializeField]
	private GameObject winState;

	[SerializeField]
	private GameObject lossState;

	[SerializeField]
	private GameObject drawState;

	[SerializeField]
	private GameObject attackMVPState;

	[SerializeField]
	private GameObject defendMVPState;

	[SerializeField]
	private GuildWarMVP attackMVP;

	[SerializeField]
	private GuildWarMVP defendMVP;

	[SerializeField]
	private RectTransform enemyBgTarget;

	private NetworkGuildWarInfo _war;

	public RectTransform EnemyBgTarget => null;

	public float Progress => 0f;

	protected override void Setup(WarTab warTab)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnWarLogTap()
	{
	}

	public void OnTopWarriorsTap()
	{
	}

	public void OnBattlefieldTap()
	{
	}

	public void OnGuildIconTap(bool isEnemy)
	{
	}

	[AsyncStateMachine(typeof(_003COpenDefenseOffenseWindow_003Ed__25))]
	private UniTask OpenDefenseOffenseWindow(CancellationToken token)
	{
		return default;
	}
}
