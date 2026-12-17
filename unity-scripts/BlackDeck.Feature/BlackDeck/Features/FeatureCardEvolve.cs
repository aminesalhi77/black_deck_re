using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureCardEvolve : BaseFeatureCardUpgrade, IFeatureCardEvolve, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCardEvolve_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureCardEvolve _003C_003E4__this;

		public IReadOnlyList<ICardBase> sacrifices;

		public IDeckCard targetCard;

		private UniTask<CardEvolveRequest>.Awaiter _003C_003Eu__1;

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
	private Action<IDataEventCardEvolve> m_OnCardEvolve;

	public static readonly List<ConfigEnums.ResourceType> SacrificeResourceTypes;

	public static readonly Dictionary<ConfigEnums.ResourceType, ConfigEnums.RarityType> SacrificeResourceTypesRarity;

	private DataFeatureCardEvolve _dataFeatureCardEvolve;

	public event Action<IDataEventCardEvolve> OnCardEvolve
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

	private void InvokeOnCardEvolve(IEventBase eventBase)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	[AsyncStateMachine(typeof(_003CCardEvolve_003Ed__9))]
	public UniTask CardEvolve(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices)
	{
		return default;
	}

	public bool IsCardReadyToEvolve(IDeckCard card)
	{
		return false;
	}

	public List<ICardBase> GetAllSacrificeCards(IDeckCard card)
	{
		return null;
	}

	public IEvolveCard GetEvolveCard(ConfigEnums.ResourceType resourceType, int rarity, int amount)
	{
		return null;
	}

	public int GetSacrificeCountForEvolve(IDeckCard card)
	{
		return 0;
	}

	public ConfigEnums.ResourceType GetEvolvePriceResourceType()
	{
		return ConfigEnums.ResourceType.Experience;
	}

	public int GetEvolvePrice(IDeckCard card)
	{
		return 0;
	}

	public bool CheckEvolvePrice(IDeckCard card)
	{
		return false;
	}

	public static ConfigEnums.RarityType GetEvolveSacrificeResourceRarity(ConfigEnums.ResourceType resType)
	{
		return ConfigEnums.RarityType.None;
	}
}
