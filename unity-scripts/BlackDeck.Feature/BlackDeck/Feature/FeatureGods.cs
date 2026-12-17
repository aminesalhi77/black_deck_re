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
using JetBrains.Annotations;

namespace BlackDeck.Feature;

[UsedImplicitly]
public class FeatureGods : FeatureBase, IFeatureGods, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLevelUp_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard dataDeckCard;

		public CancellationToken token;

		private UniTask<DataRequestGodsLevelUp>.Awaiter _003C_003Eu__1;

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
	private Action<IDeckCard> m_OnCardChanged;

	[CompilerGenerated]
	private Action m_OnCardsChanged;

	[CompilerGenerated]
	private Action m_OnShardsChanged;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureArena _featureArena;

	private IFeatureDecks _featureDecks;

	private IFeatureGuildWar _featureGuildWar;

	private DataFeatureGods _dataFeatureGods;

	private readonly List<IDeckCard> _cards;

	private readonly List<IDeckCard> _altarsLevelUpReadyList;

	private readonly List<IDeckCard> _godsLevelUpReadyList;

	private const int AltarsTopLevelUpAlertsCount = 1;

	private const int GodsTopLevelUpAlertsCount = 5;

	private const int LevelUpDiffLevelAlert = 10;

	public IReadOnlyList<IDeckCard> Cards => null;

	public IEnumerable<IDeckCard> Gods => null;

	public IEnumerable<IDeckCard> Altars => null;

	public event Action<IDeckCard> OnCardChanged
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

	public event Action OnCardsChanged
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

	public event Action OnShardsChanged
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

	public int GetUnlockPrice(string cardName)
	{
		return 0;
	}

	public int GetShardCount(string cardName)
	{
		return 0;
	}

	public string GetShardNameText(string cardImage, bool isGod)
	{
		return null;
	}

	public string GetNotCollectedText(string cardName, string cardImage, bool isGod)
	{
		return null;
	}

	public IConfigCard GetCardConfigFromShardId(string shardId, bool isGod)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLevelUp_003Ed__33))]
	public UniTask LevelUp(IDeckCard dataDeckCard, CancellationToken token)
	{
		return default;
	}

	public int GetPromoteStrength(IDeckCard deckCard)
	{
		return 0;
	}

	public int GetPromoteAbilityLevel(IDeckCard deckCard, ConfigEnums.AbilitySlot slot)
	{
		return 0;
	}

	public int GetPromotePrice(ConfigEnums.CardTypes cardType, int rank)
	{
		return 0;
	}

	public int GetPromotePrice(IDeckCard deckCard)
	{
		return 0;
	}

	public bool CheckPromotePrice(IDeckCard deckCard)
	{
		return false;
	}

	public int GetPromoteReward(IDeckCard deckCard)
	{
		return 0;
	}

	public bool CheckLevelUpPrice(IDeckCard deckCard)
	{
		return false;
	}

	public int GetLevelUpPrice(IDeckCard deckCard)
	{
		return 0;
	}

	public int GetLevelUpReward(IDeckCard deckCard)
	{
		return 0;
	}

	public void RequestFoundCardChange(ConfigEnums.CardTypes cardType = ConfigEnums.CardTypes.None)
	{
	}

	public void RequestFoundCardChange(IDeckCard deckCard)
	{
	}

	public int GetGodsDeckBuilderAlerts()
	{
		return 0;
	}

	public bool IsLevelUpAlert(IDeckCard deckCard)
	{
		return false;
	}

	public bool IsLevelUpNotification(IDeckCard deckCard)
	{
		return false;
	}

	public bool IsPromoteNotification(IDeckCard deckCard)
	{
		return false;
	}

	public void RefreshLevelUpAlerts()
	{
	}

	private void RefreshLevelUpAlertsList(List<IDeckCard> readyList, IEnumerable<IDeckCard> sourceList, int topAlertsCount)
	{
	}

	private void OnGodsCardChanged(IEventBase eventBase)
	{
	}

	private void OnGodsCardsChanged(IEventBase eventBase)
	{
	}

	private void OnGodsShardsChanged(IEventBase eventBase)
	{
	}

	private void OnGodsGlobalStrengthMultiplyChanged(IEventBase eventBase)
	{
	}

	private void OnResourcesChanged(IEventBase eventBase)
	{
	}

	private IDeckCard RefreshCard(IDataModelCard dataDeckCard)
	{
		return null;
	}

	public bool CheckAlreadyAttacked()
	{
		return false;
	}

	public string GetCardSpriteStatic(string cardImage)
	{
		return null;
	}
}
