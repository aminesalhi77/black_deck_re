using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureNotifications : FeatureBase, IFeatureNotifications, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTryShowNotificationWindowAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public FeatureNotifications _003C_003E4__this;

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

	private IFeatureGuilds _featureGuilds;

	private IFeaturePlayer _featurePlayer;

	private IFeatureMissions _featureMissions;

	private List<IDataModelMission> _completedMissions;

	private Dictionary<string, int> _eventScore;

	private Dictionary<string, int> _fragmentsDonations;

	private Dictionary<string, int> _eventSoftCurrency;

	private Dictionary<string, List<IDataModelItem>> _eventCurrency;

	private List<string> _lockWindows;

	private List<string> _openedWindows;

	private Dictionary<DataTypes.MissionType, int> _missionsTabs;

	private IDataModelMission _shownMission;

	private (string, int) _shownEventScore;

	private string _fragmentsCardId;

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void MissionCompleteHandler(IEventBase eventBase)
	{
	}

	private void ReceiveEventCurrencyHandler(IEventBase eventBase)
	{
	}

	private void ReceiveSoftCurrencyHandler(IEventBase eventBase)
	{
	}

	private void ReceiveEventScoreHandler(IEventBase eventBase)
	{
	}

	private void ReceiveBattlePassExpHandler(IEventBase eventBase)
	{
	}

	private void Prepare()
	{
	}

	private void DataEventGuildFragmentsHelpReceivedHandler(IEventBase eventBase)
	{
	}

	private bool OnClickNotificationWindow()
	{
		return false;
	}

	private void OnOpenWindow(IBaseWindow obj)
	{
	}

	private void OnAfterCloseWindow(IBaseWindow obj)
	{
	}

	private void TryShowNotificationWindow()
	{
	}

	[AsyncStateMachine(typeof(_003CTryShowNotificationWindowAsync_003Ed__27))]
	private UniTask TryShowNotificationWindowAsync(CancellationToken token)
	{
		return default;
	}

	private void TryShowMissionNotificationWindow()
	{
	}

	private void TryShowEventScoreNotificationWindow()
	{
	}

	private void TryShowSoftCurrencyNotificationWindow()
	{
	}

	private void TryShowFragmentsReceivedNotificationWindow()
	{
	}

	private void ShowMissionNotificationWindow(IDataModelMission mission)
	{
	}

	private void ShowEventScoreNotificationWindow(string eventId, int eventScore, IReadOnlyList<IDataModelItem>? loot)
	{
	}

	private void ShowFragmentsReceivedNotificationWindow(string userName, int count)
	{
	}

	public void MissionComplete(IDataModelMission mission)
	{
	}

	public void ReceiveEventScore(string eventId, int addedEventScore, SourceData source)
	{
	}

	private void ReceiveBattlePassExp(string eventId, int addedEventScore, SourceData source)
	{
	}

	private void ReceiveSoftCurrency(string eventId, int addedEventScore)
	{
	}

	public void ReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> loot)
	{
	}
}
