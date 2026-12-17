using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class TownHallFeature : FeatureBase, IFeatureTownHall, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpgradeTownHall_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TownHallFeature _003C_003E4__this;

		public ConfigEnums.FractionType fractionType;

		public bool altPrice;

		private UniTask<TownHallUpgradeRequest>.Awaiter _003C_003Eu__1;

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
	private Action<ConfigEnums.FractionType> m_OnTownHallUpgraded;

	private DataFeatureRank _dataFeatureRank;

	private DataFeatureTownHall _dataFeatureTownHall;

	public event Action<ConfigEnums.FractionType> OnTownHallUpgraded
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

	public bool IsLock()
	{
		return false;
	}

	private void InvokeOnTownHallUpgraded(IEventBase eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CUpgradeTownHall_003Ed__9))]
	public UniTask UpgradeTownHall(ConfigEnums.FractionType fractionType, bool altPrice)
	{
		return default;
	}

	public int GetCurrentLevel(ConfigEnums.FractionType fractionType)
	{
		return 0;
	}

	public int GetCurrentBonus(ConfigEnums.FractionType fractionType)
	{
		return 0;
	}

	public bool IsMaxLevel(ConfigEnums.FractionType fractionType)
	{
		return false;
	}

	public int GetNextLevelBonus(ConfigEnums.FractionType fractionType)
	{
		return 0;
	}

	public string GetUpgradePriceString(ConfigEnums.FractionType fractionType, bool altPrice)
	{
		return null;
	}

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetUpgradePrice(ConfigEnums.FractionType fractionType, bool altPrice)
	{
		return null;
	}

	public int GetAlertsCount()
	{
		return 0;
	}

	private ConfigEnums.ResourceType GetResourceForLeague(DataTypes.Leagues league)
	{
		return ConfigEnums.ResourceType.Experience;
	}

	private int GetMedalConversionRate(ConfigEnums.ResourceType from, ConfigEnums.ResourceType to)
	{
		return 0;
	}

	public bool IsCanBuyUpgrade(ConfigEnums.FractionType fractionType, bool altPrice)
	{
		return false;
	}

	public bool IsCanShowAltPrice(ConfigEnums.FractionType fractionType)
	{
		return false;
	}

	public ConfigEnums.ResourceType GetResourceTypeForUpgrade(ConfigEnums.FractionType fractionType)
	{
		return ConfigEnums.ResourceType.Experience;
	}
}
