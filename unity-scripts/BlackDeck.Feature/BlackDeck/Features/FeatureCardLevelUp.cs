using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureCardLevelUp : BaseFeatureCardUpgrade, IFeatureCardLevelUp, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCardLevelUp_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<ICardBase> sacrifices;

		public IDeckCard targetCard;

		private UniTask<CardLevelUpRequest>.Awaiter _003C_003Eu__1;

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
	private Action<IDataEventCardLevelUp> m_OnCardLevelUp;

	private static List<ConfigEnums.ResourceType> sacrificeResourceTypes;

	private DataFeatureCardLevelUp _dataFeatureCardLevelUp;

	public event Action<IDataEventCardLevelUp> OnCardLevelUp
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

	private void InvokeOnCardLevelUp(IEventBase eventBase)
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	[AsyncStateMachine(typeof(_003CCardLevelUp_003Ed__8))]
	public UniTask CardLevelUp(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrifices)
	{
		return default;
	}

	public List<ICardBase> GetAllSacrificeCards(IDeckCard card)
	{
		return null;
	}

	public ConfigEnums.ResourceType GetLevelUpPriceResourceType()
	{
		return ConfigEnums.ResourceType.Experience;
	}

	public int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards)
	{
		return 0;
	}

	public bool CheckLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards)
	{
		return false;
	}

	public ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card)
	{
		return null;
	}

	public ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp)
	{
		return null;
	}

	public int GetExpForLevel(int level, IDeckCard card)
	{
		return 0;
	}

	public int GetExpForLevel(int level, int rank)
	{
		return 0;
	}

	public IExpCard GetExpCard(ConfigEnums.ResourceType resource, int amount)
	{
		return null;
	}

	public int GetCardTotalExp(IDeckCard card)
	{
		return 0;
	}

	public int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard)
	{
		return 0;
	}

	public int GetExpFromSacrificeResource(IDeckCard upgradeCard, ConfigEnums.ResourceType resource)
	{
		return 0;
	}
}
