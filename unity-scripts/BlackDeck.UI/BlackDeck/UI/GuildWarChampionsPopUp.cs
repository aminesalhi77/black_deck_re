using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarChampionsPopUp : BaseWindowWithData<GuildWarChampionsPopUpData>, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnAutoChampionsAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarChampionsPopUp _003C_003E4__this;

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
	private struct _003COnUserDeselectedHandlerAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarChampionsPopUp _003C_003E4__this;

		public NetworkGuildWarChampion champion;

		public CancellationToken token;

		private List<string> _003CselectedUserIds_003E5__2;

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
	private struct _003COnUserSelectedHandlerAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarChampionsPopUp _003C_003E4__this;

		public NetworkGuildWarChampion champion;

		public CancellationToken token;

		private List<string> _003CselectedUserIds_003E5__2;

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
	private struct _003CRefreshGrid_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarChampionsPopUp _003C_003E4__this;

		public IEnumerable<NetworkGuildWarChampion> champions;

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
	private GameObject descriptionPanel;

	[SerializeField]
	private GameObject guildInfoPanel;

	[SerializeField]
	private GuildIconName guildIcon;

	[SerializeField]
	private TMP_Text guildPoints;

	[SerializeField]
	private GameObject guildPointsPanel;

	[SerializeField]
	[Space]
	private GuildWarAmountPanel championsAmountPanel;

	[SerializeField]
	private GuildWarAmountPanel attacksAmountPanel;

	[SerializeField]
	private GuildWarAmountPanel decksAmountPanel;

	[SerializeField]
	private GuildWarAmountPanel powersAmountPanel;

	[SerializeField]
	[Space]
	private GuildWarChampionsPopUpDynamicGrid usersGrid;

	[SerializeField]
	private EffectScroll usersScroll;

	[SerializeField]
	[Space]
	private GameObject emptyChampionsPanel;

	[SerializeField]
	private GameObject autoChampionsState;

	[SerializeField]
	private SwapStateButton autoChampionsButton;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureTutorial _featureTutorial;

	private const string PointsFormat = "<sprite name=Skull_gw> {0}";

	private readonly string InfoLocKey;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnScorePanelTap()
	{
	}

	public void OnGuildIconTap()
	{
	}

	public void OnAutoChampionsTap()
	{
	}

	private void SetupTopPanel()
	{
	}

	private void UpdateChampionsCount()
	{
	}

	private void SetupScroll()
	{
	}

	private int ChampionSort(GuildWarChampionsPopUpDynamicController x, GuildWarChampionsPopUpDynamicController y)
	{
		return 0;
	}

	private void OnUserSelectedHandler(NetworkGuildWarChampion champion)
	{
	}

	private void OnUserDeselectedHandler(NetworkGuildWarChampion champion)
	{
	}

	[AsyncStateMachine(typeof(_003COnUserSelectedHandlerAsync_003Ed__36))]
	private UniTask OnUserSelectedHandlerAsync(NetworkGuildWarChampion champion, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnUserDeselectedHandlerAsync_003Ed__37))]
	private UniTask OnUserDeselectedHandlerAsync(NetworkGuildWarChampion champion, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnAutoChampionsAsync_003Ed__38))]
	private UniTask OnAutoChampionsAsync(CancellationToken token)
	{
		return default;
	}

	private void OnGuildWarsChanged()
	{
	}

	private void OnRoleChanged(bool isPromoted)
	{
	}

	[AsyncStateMachine(typeof(_003CRefreshGrid_003Ed__41))]
	private UniTask RefreshGrid(IEnumerable<NetworkGuildWarChampion> champions, CancellationToken token)
	{
		return default;
	}

	private bool IsSelectable()
	{
		return false;
	}

	private bool IsFull()
	{
		return false;
	}
}
