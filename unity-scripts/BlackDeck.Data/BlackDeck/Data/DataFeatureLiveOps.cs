using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck.Data;

public class DataFeatureLiveOps : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class _003CGetActiveLiveOpsEvents_003Ed__25 : IEnumerable<IConfigLiveOpsEvent>, IEnumerable, IEnumerator<IConfigLiveOpsEvent>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IConfigLiveOpsEvent _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DataFeatureLiveOps _003C_003E4__this;

		private Func<IConfigLiveOpsEvent, bool> condition;

		public Func<IConfigLiveOpsEvent, bool> _003C_003E3__condition;

		private IEnumerator<string> _003C_003E7__wrap1;

		IConfigLiveOpsEvent IEnumerator<IConfigLiveOpsEvent>.Current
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
		public _003CGetActiveLiveOpsEvents_003Ed__25(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IConfigLiveOpsEvent> IEnumerable<IConfigLiveOpsEvent>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetLiveOpsEventsByCondition_003Ed__17 : IEnumerable<IConfigLiveOpsEvent>, IEnumerable, IEnumerator<IConfigLiveOpsEvent>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IConfigLiveOpsEvent _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DataFeatureLiveOps _003C_003E4__this;

		private Func<IConfigLiveOpsEvent, bool> condition;

		public Func<IConfigLiveOpsEvent, bool> _003C_003E3__condition;

		private IEnumerator<string> _003C_003E7__wrap1;

		IConfigLiveOpsEvent IEnumerator<IConfigLiveOpsEvent>.Current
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
		public _003CGetLiveOpsEventsByCondition_003Ed__17(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IConfigLiveOpsEvent> IEnumerable<IConfigLiveOpsEvent>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private DataFeatureDecks _featureDecks;

	private DataFeatureArena _featureArena;

	private DataFeatureSeason _featureSeason;

	private DataFeaturePlayer _featurePlayer;

	private DataFeatureCardCollection _featureCardCollection;

	private DataFeatureRank _dataFeatureRank;

	private readonly Dictionary<string, List<IDataModelMission>> _missions;

	private IConfigLiveOps LiveOpsConfig => null;

	public bool IsLocked => false;

	public IReadOnlyDictionary<string, List<IDataModelMission>> LiveOpsMissions => null;

	internal override void OnInitialize(IDataContext context)
	{
	}

	private void UpdateMissionData()
	{
	}

	public IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, DataTypes.MissionType missionType)
	{
		return null;
	}

	public bool IsEventActiveAndAvailable(string eventId)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CGetLiveOpsEventsByCondition_003Ed__17))]
	public IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, bool> condition)
	{
		return null;
	}

	public IConfigLiveOpsEvent GetEventConfig(string eventId)
	{
		return null;
	}

	public bool IsAvailableEvent(string eventId)
	{
		return false;
	}

	public LiveOpsLockStatus GetLiveOpsLockStatus(string id)
	{
		return LiveOpsLockStatus.Unlock;
	}

	public IConfigLiveOpsGroup GetEventGroup(string eventId)
	{
		return null;
	}

	private bool IsLockedByNewbieFeature(IConfigLiveOpsEvent checkConfig)
	{
		return false;
	}

	public IReadOnlyList<string?>? GetLiveOpsIdsByGroupId(string? groupId)
	{
		return null;
	}

	public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(ConfigEnums.LiveOpsEventType eventType)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetActiveLiveOpsEvents_003Ed__25))]
	public IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEvents(Func<IConfigLiveOpsEvent, bool> condition)
	{
		return null;
	}

	public LiveOpsStatus GetLiveOpsStatus(string id)
	{
		return LiveOpsStatus.None;
	}

	public bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup? group)
	{
		return false;
	}

	public bool IsRegularGroup(IConfigLiveOpsGroup? group)
	{
		return false;
	}

	public bool TryGetLiveOpsCurrency(string groupId, out ConfigEnums.ResourceType currency)
	{
		currency = default;
		return false;
	}

	public string GetActiveSummonLiveOps(string summonType, ConfigEnums.LiveOpsEventType type)
	{
		return null;
	}

	public int GetPoints(string eventId)
	{
		return 0;
	}
}
