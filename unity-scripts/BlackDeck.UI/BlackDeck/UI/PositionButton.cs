using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class PositionButton : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COpenBastionNextDefensePopUpAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PositionButton _003C_003E4__this;

		public CancellationToken token;

		public GuildWarBastionWindowData windowData;

		private IReadOnlyList<IGuildWarBastionInfo> _003CbastionInfos_003E5__2;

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
	private struct _003COpenBastionPopUpAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PositionButton _003C_003E4__this;

		public CancellationToken token;

		public GuildWarBastionWindowData windowData;

		private bool _003CisOffense_003E5__2;

		private bool _003CisCurrentWar_003E5__3;

		private IReadOnlyList<IGuildWarBastionInfo> _003CbastionInfos_003E5__4;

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
	private PositionInfo positionInfo;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject destroyedState;

	[SerializeField]
	private TutorialCastlePositionItem tutorialItem;

	private ConfigEnums.GuildWarPosition _warPosition;

	private bool _isLockState;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private string _attackerGuildId;

	private string _warId;

	private bool _isWar;

	public bool IsDestroyed => false;

	public override void OnCreate()
	{
	}

	public void Setup(string attackerGuildId, ConfigEnums.GuildWarPosition warPosition, IEnumerable<NetworkGuildWarChampion> champions, IEnumerable<NetworkGuildWarAction> actions, bool isCheckLock, string warId)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnPositionTap()
	{
	}

	[AsyncStateMachine(typeof(_003COpenBastionPopUpAsync_003Ed__17))]
	private UniTask OpenBastionPopUpAsync(GuildWarBastionWindowData windowData, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COpenBastionNextDefensePopUpAsync_003Ed__18))]
	private UniTask OpenBastionNextDefensePopUpAsync(GuildWarBastionWindowData windowData, CancellationToken token)
	{
		return default;
	}
}
