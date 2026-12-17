using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

internal class ConfigLiveOpsSummon : BaseConfig, IConfigLiveOpsSummon, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public IModuleConfigCards configCards;

		public Func<string, CardConfig> _003C_003E9__0;

		internal CardConfig _003CGetCards_003Eb__0(string x)
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetCards_003Ed__36 : IEnumerable<DataSummonCard>, IEnumerable, IEnumerator<DataSummonCard>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private DataSummonCard _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IModuleConfigCards configCards;

		public IModuleConfigCards _003C_003E3__configCards;

		private IDataSummonPanelConfig summonPanelConfig;

		public IDataSummonPanelConfig _003C_003E3__summonPanelConfig;

		private _003C_003Ec__DisplayClass36_0 _003C_003E8__1;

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
		public _003CGetCards_003Ed__36(int _003C_003E1__state)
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

	[SerializeField]
	private string spacialTileBackground;

	[SerializeField]
	private string spacialIcon;

	[SerializeField]
	private string spacialBackground;

	[SerializeField]
	protected ConfigEnums.ResourceType summonResource;

	[SerializeField]
	protected string featuredSoftCurrency;

	[SerializeField]
	private int featuredCurrencyPrice;

	[SerializeField]
	private string featuredCurrencyCategory;

	[SerializeField]
	private string goPlaces;

	[SerializeField]
	private string chip3DName;

	[SerializeField]
	protected DataSummonPanelConfig summonPanelsConfig;

	[SerializeField]
	protected DataSummonPanels summonPanels;

	private ObscuredInt _obscuredFeaturedCurrencyPrice;

	public IDataSummonPanelConfig SummonPanelConfig => null;

	public string SpacialTileBackground => null;

	public string SpacialIcon => null;

	public string SpacialBackground => null;

	public ConfigEnums.ResourceType SummonResource => ConfigEnums.ResourceType.Experience;

	public string FeaturedSoftCurrency => null;

	public string FeaturedCurrencyCategory => null;

	public int FeaturedCurrencyPrice => 0;

	public string Chip3DName => null;

	public string GoPlaces => null;

	public IDataSummonPanel GetSummonPanel(IModuleConfigCards configCards)
	{
		return null;
	}

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnAfterDeserialize()
	{
	}

	public bool HasCard(string cardId)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CGetCards_003Ed__36))]
	private IEnumerable<DataSummonCard> GetCards(IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards)
	{
		return null;
	}
}
