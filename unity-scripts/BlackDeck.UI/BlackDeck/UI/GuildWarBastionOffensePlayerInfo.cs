using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarBastionOffensePlayerInfo : GuildWarBastionBasePlayerInfo
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimEmptySlotAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBastionOffensePlayerInfo _003C_003E4__this;

		public CancellationToken token;

		private UniTask<System.Collections.Generic.IReadOnlyList<NetworkGuildWarAction>>.Awaiter _003C_003Eu__1;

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
	private struct _003COpenPreBattleWindow_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBastionOffensePlayerInfo _003C_003E4__this;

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
	[Space]
	private GameObject grayBackState;

	[SerializeField]
	private GameObject violetBackState;

	[SerializeField]
	private GameObject yellowBackState;

	[SerializeField]
	[Space]
	private TMP_Text emptyInfoText;

	[SerializeField]
	[Space]
	private TMP_Text skullText;

	[SerializeField]
	private TMP_Text pointsText;

	[SerializeField]
	private TMP_Text statusText;

	[SerializeField]
	private Image winImage;

	[SerializeField]
	private Image lockImage;

	[SerializeField]
	private GameObject inFightState;

	private bool _isBastionClose;

	private int _position;

	private string _warId;

	private UniTask _emptyClaimTask;

	public void SetupEmpty(string warId, bool isBastionClose, int position)
	{
	}

	public void SetupEmptyCollected(int attackPoints)
	{
	}

	public void SetupUser(IGuildWarBastionInfo bastionInfo, int position, bool isDefenderAlive, bool isInFight)
	{
	}

	public void SetupUser(NetworkGuildWarChampion champion, bool isBastionClose, int position, int deckIndex)
	{
	}

	public void OpenPlayerInfoOnClick()
	{
	}

	private void SetupPointsText(IGuildWarBastionInfo bastionInfo)
	{
	}

	private void EmptySlotButtonAction()
	{
	}

	[AsyncStateMachine(typeof(_003CClaimEmptySlotAsync_003Ed__21))]
	private UniTask ClaimEmptySlotAsync(CancellationToken token)
	{
		return default;
	}

	private void CollectedSlotButtonAction()
	{
	}

	private void InFightButtonAction()
	{
	}

	private void AttackButtonAction()
	{
	}

	private void VictoryButtonAction()
	{
	}

	[AsyncStateMachine(typeof(_003COpenPreBattleWindow_003Ed__26))]
	private UniTask OpenPreBattleWindow(CancellationToken token)
	{
		return default;
	}

	private void ShowBastionCloseInfo(bool isChampion)
	{
	}

	public override void ResetElement()
	{
	}
}
