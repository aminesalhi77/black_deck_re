using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LiveOpsConfig", menuName = "ScriptableObject/LiveOps/LiveOpsConfig", order = 103)]
public class ConfigLiveOps : BaseConfig, IConfigLiveOps, IAutoConfigurable, IAutoValidatable, IConfigServer
{
	[CompilerGenerated]
	private sealed class _003CGetLiveOpsIdsByGroup_003Ed__32 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string groupId;

		public string _003C_003E3__groupId;

		public ConfigLiveOps _003C_003E4__this;

		private bool _003CisRegular_003E5__2;

		private List<ConfigLiveOpsEvent>.Enumerator _003C_003E7__wrap2;

		string IEnumerator<string>.Current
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
		public _003CGetLiveOpsIdsByGroup_003Ed__32(int _003C_003E1__state)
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
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[JsonIgnore]
	[SerializeField]
	internal List<ConfigLiveOpsEvent> liveOps;

	[SerializeField]
	[JsonIgnore]
	internal List<ConfigLiveOpsGroup> groups;

	[SerializeField]
	[JsonIgnore]
	internal int calculatingMinutes;

	private Dictionary<string, IConfigLiveOpsEvent>? _liveOpsCache;

	private Dictionary<string, IConfigMission>? _missionsCache;

	private Dictionary<int, IConfigMission>? _missionsIndexCache;

	private Dictionary<string, IConfigLiveOpsGroup>? _liveOpsGroupCache;

	private Dictionary<string, IConfigLiveOpsGroup>? _liveOpsGroupMap;

	private Dictionary<string, List<string>>? _groupToLiveOpsIdMap;

	private const string regularGroupId = "Regular";

	[JsonIgnore]
	public IReadOnlyList<IConfigLiveOpsEvent> LiveOps => null;

	[JsonIgnore]
	public IReadOnlyList<IConfigLiveOpsGroup> Groups => null;

	[JsonIgnore]
	public int CalculatingMinutes => 0;

	[JsonIgnore]
	public string RegularGroupId => null;

	private IReadOnlyDictionary<string, IConfigLiveOpsGroup> LiveOpsGroupCache => null;

	private IReadOnlyDictionary<string, IConfigLiveOpsGroup> LiveOpsGroupMap => null;

	private IReadOnlyDictionary<string, List<string>> GroupToLiveOpsIdMap => null;

	private IDictionary<string, IConfigLiveOpsEvent> LiveOpsCache => null;

	public void Initialize(IDataPlayer playerData)
	{
	}

	private void ProcessGroups(List<ConfigLiveOpsEvent> configLiveOpsEvents)
	{
	}

	public IConfigLiveOpsEvent GetLiveOps(string eventId)
	{
		return null;
	}

	public IConfigMission GetMission(string missionId)
	{
		return null;
	}

	public IConfigMission GetMission(int index)
	{
		return null;
	}

	public IReadOnlyList<string?>? GetLiveOpsIdsByGroupId(string? groupId)
	{
		return null;
	}

	public IConfigLiveOpsGroup GetLiveOpsGroup(string eventId)
	{
		return null;
	}

	public bool IsValidLiveOpsVersion(string subId, int version)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CGetLiveOpsIdsByGroup_003Ed__32))]
	public IEnumerable<string> GetLiveOpsIdsByGroup(string groupId)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}

	private void ProcessSeasonEvents(List<ConfigLiveOpsEvent> allEvents)
	{
	}

	public JToken GetServerJson()
	{
		return null;
	}

	public void OverrideEventsDateTime(IEnumerable<string> eventIds, SerializableDateTimeUtc dateTime, int duration)
	{
	}
}
