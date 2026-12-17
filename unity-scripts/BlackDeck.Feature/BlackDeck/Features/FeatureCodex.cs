using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureCodex : FeatureBase, IFeatureCodex, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimReward_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public FeatureCodex _003C_003E4__this;

		public string cardId;

		public CancellationToken token;

		private ClaimRewardCardRequest _003Crequest_003E5__2;

		private UniTask<ClaimRewardCardRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CMarkAsSeen_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string cardId;

		public CancellationToken token;

		public Action action;

		private UniTask<RemoveNewFoundCardBadgeRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CRefreshFoundCards_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureCodex _003C_003E4__this;

		public CancellationToken token;

		private UniTask<RefreshFoundCardsRequest>.Awaiter _003C_003Eu__1;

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
	private Action m_OnCodexChanged;

	private IFeatureMissions _featureMissions;

	private IFeatureTimer _featureTimer;

	private DataFeatureCodex _dataFeatureCodex;

	private readonly Dictionary<ConfigEnums.FractionType, List<IConfigCard>> _cardsDict;

	private DateTime _cacheUpdateTime;

	private List<IConfigCard>? _allCards;

	public event Action OnCodexChanged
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

	private void InvokeOnCodexChanged()
	{
	}

	[AsyncStateMachine(typeof(_003CRefreshFoundCards_003Ed__12))]
	public UniTask<bool> RefreshFoundCards(CancellationToken token)
	{
		return default;
	}

	public int GetFoundCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
	{
		return 0;
	}

	public int GetNewCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
	{
		return 0;
	}

	public IEnumerable<IDataModelMission> GetProgressMissionsToCollect()
	{
		return null;
	}

	public int GetNotClaimRewardCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
	{
		return 0;
	}

	public int GetTotalCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
	{
		return 0;
	}

	public IEnumerable<IConfigCard> GetAllCards()
	{
		return null;
	}

	public IEnumerable<IConfigCard> GetCardsByFraction(ConfigEnums.FractionType fraction)
	{
		return null;
	}

	public bool IsCardFound(string cardId)
	{
		return false;
	}

	public bool IsCardNew(string cardId)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CMarkAsSeen_003Ed__22))]
	public UniTask MarkAsSeen(string cardId, Action action, CancellationToken token)
	{
		return default;
	}

	public IReadOnlyList<IDataModelItem> GetCardReward(string cardId)
	{
		return null;
	}

	public bool IsCardReward(string cardId)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CClaimReward_003Ed__25))]
	public UniTask<IReadOnlyList<IDataModelItem>> ClaimReward(string cardId, CancellationToken token)
	{
		return default;
	}

	private void CheckCache()
	{
	}
}
