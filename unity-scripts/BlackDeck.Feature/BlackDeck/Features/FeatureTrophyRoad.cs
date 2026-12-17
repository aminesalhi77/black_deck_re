using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureTrophyRoad : FeatureBase, IFeatureTrophyRoad, IFeature, ILocalizable
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimBonusRewards_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTrophyRoad _003C_003E4__this;

		public string trophyRoadId;

		private UniTask<DataTrophyRoadClaimBonusRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CClaimReward_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTrophyRoad _003C_003E4__this;

		public IDataModelMission reward;

		public CancellationToken token;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	private struct _003CPrepareConfigs_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTrophyRoad _003C_003E4__this;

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

	[CompilerGenerated]
	private Action<string>? m_OnScoreChanged;

	private IUI? _ui;

	private IData? _data;

	private IAssets? _assets;

	private ILocalization? _localization;

	private IFeatureLiveOps? _featureLiveOps;

	private IFeatureRewards? _featureRewards;

	private IFeatureMissions? _featureMissions;

	private IFeaturePlayer? _featurePlayer;

	private IFeatureTimer? _featureTimer;

	private DataFeatureTrophyRoad _dataFeatureTrophyRoad;

	private ITrophyRoadPlayerDataModel? _playerDataModel;

	private ITrophyRoadConfigProvider? _configProvider;

	private bool _isInitialized;

	private const string TooltipsLocalizeKey = "PopUps.TrophyRoad.FindPopUp";

	private const string TimerLocalizeKey = "Windows.TrophyRoad.Timer.Text";

	private const string AlternativeTimerLocalizeKey = "Windows.TrophyRoad.Timer.AlternativeText";

	private const string RewardLocalizeKey = "PopUps.TrophyRoad.ClaimRewardPopUp";

	private const string CollectedLocalizeKey = "PopUps.TrophyRoad.CollectedReward";

	private Dictionary<string, IConfigLiveOpsEvent> ProgressCurrencyToConfigMap => null;

	private static string CollectedRewardInfoKey => null;

	private static string CollectedRewardLabelKey => null;

	private static string RewardPopUpTitleKey => null;

	private static string FindPopUpInfoKey => null;

	private static string FindPopUpLabelKey => null;

	public event Action<string>? OnScoreChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public LocalizationValidationResult ValidateLocalizations(ILocalization localization)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CClaimBonusRewards_003Ed__36))]
	public UniTask ClaimBonusRewards(string trophyRoadId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClaimReward_003Ed__37))]
	public UniTask ClaimReward(IDataModelMission reward, CancellationToken token)
	{
		return default;
	}

	public string GetLastTimeText(string trophyRoadId)
	{
		return null;
	}

	public string GetAlternativeTimeText(string trophyRoadId)
	{
		return null;
	}

	public int GetHoursToEnd(string trophyRoadId)
	{
		return 0;
	}

	public string GetTrophyRoadBySoftCurrency(string softCurrencyId)
	{
		return null;
	}

	public void OpenWindow(string trophyRoadId, Action? onInfoButtonClick, Action? onShopButtonClick, IConfigLiveOpsEvent shopEventConfig)
	{
	}

	public void ShowBonusRewardPopUp(string trophyRoadId)
	{
	}

	public void ShowTransitionPopUp(string trophyRoadId)
	{
	}

	public void ShowCollectedPopUp(string trophyRoadId, RectTransform rectTransform)
	{
	}

	public void ShowLootPopUp(string trophyRoadId, IDataModelItem loot, int index)
	{
	}

	public float GetEventProgress(string trophyRoadId)
	{
		return 0f;
	}

	public IReadOnlyList<IDataModelMission> GetRewardMissions(string trophyRoadId)
	{
		return null;
	}

	public int GetRewardLevel(string trophyRoadId, string rewardId)
	{
		return 0;
	}

	public IDataModelMission GetNextRewardMission(string trophyRoadId)
	{
		return null;
	}

	public int GetNextLevel(string trophyRoadId)
	{
		return 0;
	}

	public bool IsCompleted(string trophyRoadId)
	{
		return false;
	}

	public int GetBonusRewardsCount(string trophyRoadId)
	{
		return 0;
	}

	public List<IDataModelMission> GetUncompletedSpecialRewardMissions(string trophyRoadId)
	{
		return null;
	}

	public int GetAlertCount(string trophyRoadId)
	{
		return 0;
	}

	public List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs()
	{
		return null;
	}

	private IReadOnlyList<IDataModelMission> GetUncollectedMissions(string trophyRoadId)
	{
		return null;
	}

	private int GetPointsToComplete(string trophyRoadId)
	{
		return 0;
	}

	private IDataModelMission GetBonusLevel(string trophyRoadId)
	{
		return null;
	}

	private int GetEventPoints(string trophyRoadId)
	{
		return 0;
	}

	private int GetBonusMissionIndex(string trophyRoadId)
	{
		return 0;
	}

	private void OnSoftCurrencyChanged(IEventBase baseEvent)
	{
	}

	private void OnMissionComplete(IEventBase baseEvent)
	{
	}

	private void OnMissionStatusChanged(IEventBase baseEvent)
	{
	}

	private void OnMissionStatusChanged(DataModelMission missionModel)
	{
	}

	private void OnMissionStatusChanged(IConfigMission missionConfig)
	{
	}

	[AsyncStateMachine(typeof(_003CPrepareConfigs_003Ed__67))]
	private UniTask PrepareConfigs()
	{
		return default;
	}
}
