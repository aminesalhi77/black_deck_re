using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Features;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Feature;

public class FeatureCardLevelCap : FeatureBase, IFeatureCardLevelCap, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpgradeLevelCap_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SourceData source;

		public CancellationToken token;

		private UniTask<DataRequestUpgradeCardLevelCap>.Awaiter _003C_003Eu__1;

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
	private Action? m_OnCardLevelCapUpgraded;

	private IFeatureCardCollection _featureCardCollection;

	private DataFeatureCardLevelCap _dataFeatureCardLevelCap;

	public bool IsUnlock => false;

	public int AlertsCount => 0;

	public int CurrentMaxCardLevelCap => 0;

	public int NextMaxCardLevelCap => 0;

	private IConfigTownHallCardLevelCap? CurrentCardLevelCapConfig => null;

	public IConfigTownHallCardLevelCap NextCardLevelCapConfig => null;

	public event Action? OnCardLevelCapUpgraded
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

	public int GetCurrentMaxCardLevel(IDeckCard deckCard)
	{
		return 0;
	}

	public int GetCurrentMaxCardLevel(int rank, ConfigEnums.RarityType rarityType)
	{
		return 0;
	}

	private void CardLevelCapUpgradedHandler(IEventBase eventBase)
	{
	}

	public (bool, bool) CanUpgradeLevelCap()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpgradeLevelCap_003Ed__23))]
	public UniTask UpgradeLevelCap(SourceData source, CancellationToken token)
	{
		return default;
	}

	public void FindLevelUpPoints()
	{
	}
}
