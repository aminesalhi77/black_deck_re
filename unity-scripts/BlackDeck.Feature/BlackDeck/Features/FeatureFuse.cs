using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureFuse : FeatureBase, IFeatureFuse, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CFuse_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action onComplete;

		public FeatureFuse _003C_003E4__this;

		public string fuseId;

		private UniTask<FuseCardRequest>.Awaiter _003C_003Eu__1;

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
	private Action<string, int, string> m_OnSelectedCardChanged;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTimer _featureTimer;

	private IFeatureArena _featureArena;

	private IFeatureSparringPit _featureSparringPit;

	private IFeatureMail _featureMail;

	private DataFeatureFuse _dataFeatureFuse;

	private DataFeatureRank _dataFeatureRank;

	public event Action<string, int, string> OnSelectedCardChanged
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

	private void InvokeOnSelectedCardChanged(IEventBase eventBase)
	{
	}

	public IReadOnlyList<IConfigFuseCard> GetAllMainFuses()
	{
		return null;
	}

	public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id)
	{
		return null;
	}

	public void SelectCard(string fuseId, int slotIndex, string fullCardId)
	{
	}

	public string GetSelectedCardId(string fuseID, int slotIndex)
	{
		return null;
	}

	public bool IsCardIdSelected(string fuseId, string cardId)
	{
		return false;
	}

	public IDeckCard GetSelectedCard(string fuseId, int slotIndex)
	{
		return null;
	}

	private void CheckCardForFuseSelect()
	{
	}

	private void CheckCardHasEquipment(IEventBase eventBase)
	{
	}

	public bool IsFuseReady(string fuseId)
	{
		return false;
	}

	public void RemoveSelectedCard(List<string> cardIds)
	{
	}

	[AsyncStateMachine(typeof(_003CFuse_003Ed__23))]
	public UniTask Fuse(string fuseId, Action onComplete)
	{
		return default;
	}

	public IReadOnlyList<IConfigCard> GetMainInfo()
	{
		return null;
	}

	public List<IDeckCard> CreateSubCardData(string mainFuseId)
	{
		return null;
	}

	public bool IsLimitedTimeEvent(string mainFuseId)
	{
		return false;
	}

	public bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig)
	{
		return false;
	}

	public TimeSpan GetTimer(string mainFuseId)
	{
		return default;
	}

	public FuseCardStatus GetStatus(string fuseId, int slotIndex)
	{
		return FuseCardStatus.None;
	}

	public bool IsCanSelectCard(IDeckCard card, string fuseId, int slotIndex)
	{
		return false;
	}

	public bool IsLimitedEvent(string fuseId)
	{
		return false;
	}

	public int GetLostFuseLimit(string fuseId)
	{
		return 0;
	}

	public int GetCountAlertsInFuse()
	{
		return 0;
	}

	public void AlertsShowed()
	{
	}

	public bool IsPossibleUseCard(IDeckCard card)
	{
		return false;
	}
}
