using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Features;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Feature;

public class FeatureCardTraits : BaseFeatureCardUpgrade, IFeatureCardTraits, IFeature, IFeatureUpdate
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTraitLevelUp_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<ICardBase> sacrifices;

		public IDeckCard upgradeCard;

		public CancellationToken token;

		private UniTask<DataRequestTraitLevelUp>.Awaiter _003C_003Eu__1;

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
	private Action<IDataEventCardTraitify>? m_OnCardTraitify;

	private DataFeatureCardEvolve _dataFeatureCardEvolve;

	private DataFeatureCardTraits _dataFeatureCardTraits;

	public event Action<IDataEventCardTraitify>? OnCardTraitify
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

	public bool IsSupportTraits(IConfigCard card)
	{
		return false;
	}

	public bool IsCanTraits(IDeckCard card)
	{
		return false;
	}

	public bool IsEnoughResourcesToTrait(IDeckCard card)
	{
		return false;
	}

	public bool CheckTraitLevelUp(IDeckCard card, int sacrificeCount)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CTraitLevelUp_003Ed__11))]
	public UniTask TraitLevelUp(IDeckCard upgradeCard, IReadOnlyList<ICardBase> sacrifices, CancellationToken token)
	{
		return default;
	}

	public int PriceCoinTraitLevelUp(IDeckCard card)
	{
		return 0;
	}

	public int PriceStarDustTraitLevelUp(IDeckCard card)
	{
		return 0;
	}

	public List<ICardBase> GetAllSacrificeCards(IDeckCard card)
	{
		return null;
	}

	public int GetSacrificeCountForTraitify(IDeckCard card)
	{
		return 0;
	}

	public int GetSacrificeCardRankForTraitify(IDeckCard card)
	{
		return 0;
	}

	private void InvokeOnCardTraitify(IEventBase eventBase)
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}
}
