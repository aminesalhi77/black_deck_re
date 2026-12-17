using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SummonConfig", menuName = "ScriptableObject/SummonConfig")]
internal class SummonConfig : BaseConfig, IConfigSummon, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public IModuleConfigCards configCards;

		public Func<string, CardConfig> _003C_003E9__0;

		internal CardConfig _003CGetCards_003Eb__0(string x)
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetCards_003Ed__14 : IEnumerable<DataSummonCard>, IEnumerable, IEnumerator<DataSummonCard>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private DataSummonCard _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IModuleConfigCards configCards;

		public IModuleConfigCards _003C_003E3__configCards;

		private IDataSummonPanelConfig summonPanelConfig;

		public IDataSummonPanelConfig _003C_003E3__summonPanelConfig;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		private IEnumerator<IDataSummonItem> _003C_003E7__wrap1;

		DataSummonCard IEnumerator<DataSummonCard>.Current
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
		public _003CGetCards_003Ed__14(int _003C_003E1__state)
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
		IEnumerator<DataSummonCard> IEnumerable<DataSummonCard>.GetEnumerator()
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
	private sealed class _003CGetGuaranteedSummonRarity_003Ed__13 : IEnumerable<ConfigEnums.SummonRarityType>, IEnumerable, IEnumerator<ConfigEnums.SummonRarityType>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private ConfigEnums.SummonRarityType _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string summonType;

		public string _003C_003E3__summonType;

		ConfigEnums.SummonRarityType IEnumerator<ConfigEnums.SummonRarityType>.Current
		{
			[DebuggerHidden]
			get
			{
				return ConfigEnums.SummonRarityType.UnitCommon;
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
		public _003CGetGuaranteedSummonRarity_003Ed__13(int _003C_003E1__state)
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
		IEnumerator<ConfigEnums.SummonRarityType> IEnumerable<ConfigEnums.SummonRarityType>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[Header("Data")]
	[Header("Summon config")]
	[SerializeField]
	protected List<DataSummonPanelConfig> summonPanelConfigs;

	[Header("Panels")]
	[SerializeField]
	protected List<DataSummonPanels> summoningPanels;

	[Header("Events")]
	[SerializeField]
	private List<DataSummonEvent> summonEvents;

	private bool _is3DChip;

	private bool _canPurchaseChipsViaGems;

	public IReadOnlyList<IDataSummonPanelConfig> SummonPanelConfigs => null;

	public IReadOnlyList<IDataSummonPanel> SummonPanels => null;

	public IReadOnlyList<IDataSummonEvent> SummonEvents => null;

	public void InitSummonPanelConfigs(IDataSummonPanel summonPanel, IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards)
	{
	}

	public IDataSummonEvent GetSummonEvent(string id)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetGuaranteedSummonRarity_003Ed__13))]
	public IEnumerable<ConfigEnums.SummonRarityType> GetGuaranteedSummonRarity(string summonType)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetCards_003Ed__14))]
	private IEnumerable<DataSummonCard> GetCards(IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
