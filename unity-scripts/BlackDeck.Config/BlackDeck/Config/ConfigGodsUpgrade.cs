using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGodsUpgrade", menuName = "ScriptableObject/Configs/ConfigGodsUpgrade", order = 0)]
public class ConfigGodsUpgrade : BaseConfig, IConfigGodsUpgrade, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class _003CGetAbilityRanks_003Ed__13 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ConfigGodsUpgrade _003C_003E4__this;

		private string cardName;

		public string _003C_003E3__cardName;

		private ConfigEnums.AbilitySlot slot;

		public ConfigEnums.AbilitySlot _003C_003E3__slot;

		private RankData[] _003CrankData_003E5__2;

		private int _003Clevel_003E5__3;

		private int _003Ci_003E5__4;

		int IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return 0;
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
		public _003CGetAbilityRanks_003Ed__13(int _003C_003E1__state)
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<int> IEnumerable<int>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[SerializeField]
	private List<RankData> strengthByRank;

	[SerializeField]
	private List<ConfigGodsUpgradeLevel> levels;

	[SerializeField]
	private List<InfoData> infos;

	private Dictionary<string, RankData[]> _godsLevelsConfig;

	private Dictionary<string, RankData[]> GodsLevelsConfig => null;

	public int GetStrength(string cardName, int rank, int level)
	{
		return 0;
	}

	public float GetGlobalStrengthMultipl(int level)
	{
		return 0f;
	}

	public int GetAbilityLevel(string cardName, int rank, ConfigEnums.AbilitySlot slot)
	{
		return 0;
	}

	public int GetPromotePrice(int rank)
	{
		return 0;
	}

	public int GetPromoteReward(int rank)
	{
		return 0;
	}

	public int GetLevelUpPrice(int level)
	{
		return 0;
	}

	public int GetLevelUpReward(int level)
	{
		return 0;
	}

	[IteratorStateMachine(typeof(_003CGetAbilityRanks_003Ed__13))]
	public IEnumerable<int> GetAbilityRanks(string cardName, ConfigEnums.AbilitySlot slot)
	{
		return null;
	}

	private Dictionary<string, RankData[]> CreateGodsLevelsConfig()
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
