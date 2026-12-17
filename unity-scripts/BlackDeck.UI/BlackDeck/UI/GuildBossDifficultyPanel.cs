using System;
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

public class GuildBossDifficultyPanel : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CChestClaimAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildBossDifficultyPanel _003C_003E4__this;

		public CancellationToken token;

		private UniTask<(IDataModelGuildBossChest chestData, System.Collections.Generic.IReadOnlyList<IDataModelItem> rewards)>.Awaiter _003C_003Eu__1;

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
	private struct _003COpenPreBattleWindow_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildBossDifficultyPanel _003C_003E4__this;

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
	private struct _003CTopUsersAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildBossDifficultyPanel _003C_003E4__this;

		public CancellationToken token;

		private UniTask<System.Collections.Generic.IReadOnlyList<UserDamageInfo>>.Awaiter _003C_003Eu__1;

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
	private Image lightImage;

	[SerializeField]
	private GuildBossDifficulty guildBossDifficulty;

	[SerializeField]
	private TMP_Text damageText;

	[SerializeField]
	private TMP_Text energyText;

	[SerializeField]
	private GuildBossHpPanel hpPanel;

	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private DefaultButton playersButton;

	[SerializeField]
	private SwapStateButton chestButton;

	[SerializeField]
	private GameObject bgNormalState;

	[SerializeField]
	private GameObject bgDisabledState;

	[SerializeField]
	private GameObject disabledState;

	[SerializeField]
	private GameObject disabledPlayersState;

	[SerializeField]
	private GameObject energyState;

	[SerializeField]
	private GameObject lockState;

	[SerializeField]
	private Transform chestIconRoot;

	[SerializeField]
	private GameObject chestIconState;

	[SerializeField]
	private Animation chestAnimation;

	[SerializeField]
	[Space]
	private DownloadImage attackedUserIcon;

	[SerializeField]
	private TMP_Text attackedTimeText;

	[SerializeField]
	private TMP_Text attackedCountText;

	[SerializeField]
	private GameObject attackedUserState;

	[SerializeField]
	private GameObject attackedCountState;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureDecks _featureDecks;

	private IFeatureTimer _featureTimer;

	private IConfigGuildBoss _bossConfig;

	private IConfigGuildBossDifficulty _bossDifficultyConfig;

	private bool _isActiveState;

	private bool _isOpenState;

	private bool _isDisabledState;

	private bool _isChestState;

	private ProgressChest _chest;

	private NetworkUserInfo _userAttackedLast;

	private DateTime _userAttackedTime;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	[AsyncStateMachine(typeof(_003COpenPreBattleWindow_003Ed__39))]
	private UniTask OpenPreBattleWindow(CancellationToken token)
	{
		return default;
	}

	public void OnTopUsersTap()
	{
	}

	public void OnChestTap()
	{
	}

	public void UpdateInfoCurrent()
	{
	}

	private void UpdateInfo(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig)
	{
	}

	private void OnGuildBossesChanged()
	{
	}

	private void OnGuildBossesStateChanged()
	{
	}

	private void OnGuildBossChestClaimed(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty difficulty)
	{
	}

	[AsyncStateMachine(typeof(_003CTopUsersAsync_003Ed__47))]
	private UniTask TopUsersAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CChestClaimAsync_003Ed__48))]
	private UniTask ChestClaimAsync(CancellationToken token)
	{
		return default;
	}

	private void OnTimerUpdated()
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}
}
