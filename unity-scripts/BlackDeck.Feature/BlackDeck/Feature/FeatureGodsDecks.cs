using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Features;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Feature;

[UsedImplicitly]
public class FeatureGodsDecks : FeatureBase, IFeatureGodsDecks, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCopyDeck_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGodsDecks _003C_003E4__this;

		public string sourceDeckId;

		public string targetDeckId;

		public CancellationToken token;

		private UniTask<DataRequestCopyGodsDeck>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCopyGuildWarGodsAttackDeck_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGodsDecks _003C_003E4__this;

		public CancellationToken token;

		private int _003CdeckCount_003E5__2;

		private int _003Ci_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CEquipUnEquipCard_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string deckSid;

		public Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds;

		public List<string> allCardIds;

		public FeatureGodsDecks _003C_003E4__this;

		public CancellationToken token;

		private UniTask<GodsDeckEquipUnEquipRequest>.Awaiter _003C_003Eu__1;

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

	private IFeatureGods _featureGods;

	private IFeatureDecks _featureDecks;

	public override void OnInitialized()
	{
	}

	[AsyncStateMachine(typeof(_003CEquipUnEquipCard_003Ed__3))]
	public UniTask EquipUnEquipCard(string deckSid, Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds, List<string> allCardIds, CancellationToken token)
	{
		return default;
	}

	public IDeckCard GetDeckCard(string cardId)
	{
		return null;
	}

	public IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deck)
	{
		return null;
	}

	public IReadOnlyList<IDeckCard> GetDeckCards(string deckId)
	{
		return null;
	}

	public IDeckCard GetDeckAltarCard(string deckId)
	{
		return null;
	}

	public List<IDeckCard> GetDeckGodsCards(string deckId)
	{
		return null;
	}

	public BigNumber GetDeckPower(string deckId)
	{
		return default;
	}

	public bool IsGodsDeck(ConfigEnums.DeckType deckType)
	{
		return false;
	}

	public bool IsGodsDeck(string deckId)
	{
		return false;
	}

	public bool IsDeckComplete(string deckId)
	{
		return false;
	}

	public bool CanUnEquipDefendCard(string cardId)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CCopyGuildWarGodsAttackDeck_003Ed__14))]
	public UniTask CopyGuildWarGodsAttackDeck(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCopyDeck_003Ed__15))]
	private UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token)
	{
		return default;
	}
}
