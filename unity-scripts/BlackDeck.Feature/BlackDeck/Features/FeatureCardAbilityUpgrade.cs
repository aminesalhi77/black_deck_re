using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureCardAbilityUpgrade : BaseFeatureCardUpgrade, IFeatureCardAbilityUpgrade, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCardAbilityUpgrade_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureCardAbilityUpgrade _003C_003E4__this;

		public IReadOnlyList<ICardBase> sacrifices;

		public IDeckCard targetCard;

		private UniTask<CardAbilityUpgradeRequest>.Awaiter _003C_003Eu__1;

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
	private Action<IDataEventCardAbilityUpgraded> m_OnCardAbilityUpgraded;

	private static readonly List<ConfigEnums.ResourceType> SacrificeResourceTypes;

	private static readonly Dictionary<ConfigEnums.ResourceType, ConfigEnums.RarityType> SacrificeResourceTypesRarity;

	private IFeatureDecks _featureDecks;

	private IFeatureSparringPit _featureSparringPit;

	private DataFeatureCardAbilityUpgrade _dataFeatureCardAbilityUpgrade;

	public event Action<IDataEventCardAbilityUpgraded> OnCardAbilityUpgraded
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

	private void InvokeOnCardAbilityUpgraded(IEventBase eventBase)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	[AsyncStateMachine(typeof(_003CCardAbilityUpgrade_003Ed__11))]
	public UniTask CardAbilityUpgrade(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices)
	{
		return default;
	}

	public List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard)
	{
		return null;
	}

	public bool IsNotification(IDeckCard deckCard)
	{
		return false;
	}

	private ConfigEnums.RarityType GetSacrificeResourceRarity(ConfigEnums.ResourceType resType)
	{
		return ConfigEnums.RarityType.None;
	}

	public int GetCardAbilityUpgradeCountAvailable(IDeckCard card)
	{
		return 0;
	}

	public List<int> GetAbilityUpgradableSlots(IDeckCard card)
	{
		return null;
	}

	public int GetCardAbilityUpgradeCountAvailableForSlot(ConfigEnums.AbilitySlot slot, IDeckCard card)
	{
		return 0;
	}

	public ConfigEnums.ResourceType GetAbilityUpgradePriceResourceType()
	{
		return ConfigEnums.ResourceType.Experience;
	}

	public int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount)
	{
		return 0;
	}

	public bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount)
	{
		return false;
	}
}
