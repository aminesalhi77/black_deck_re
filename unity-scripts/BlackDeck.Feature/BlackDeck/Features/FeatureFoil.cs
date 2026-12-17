using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureFoil : FeatureBase, IFeatureFoil, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CResetFoil_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard dataDeckCard;

		public SourceData source;

		public CancellationToken token;

		private UniTask<DataRequestResetCardFoil>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpgradeFoil_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard dataDeckCard;

		public int totalPrice;

		public int nextFoilLevel;

		public bool isMaxUpgrade;

		public CancellationToken token;

		private UniTask<DataRequestUpgradeCardFoil>.Awaiter _003C_003Eu__1;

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

	public bool IsCardSupportFoil(IDeckCard card)
	{
		return false;
	}

	public void OpenFoilCardWindow(IDeckCard deckCard)
	{
	}

	[AsyncStateMachine(typeof(_003CUpgradeFoil_003Ed__2))]
	public UniTask UpgradeFoil(IDeckCard dataDeckCard, int totalPrice, int nextFoilLevel, bool isMaxUpgrade, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CResetFoil_003Ed__3))]
	public UniTask ResetFoil(IDeckCard dataDeckCard, SourceData source, CancellationToken token)
	{
		return default;
	}

	public (int, int) GetPossibleFoilUpgrades(IDeckCard deckCard, bool isMaxLevelUpgrade)
	{
		return default;
	}

	public int GetFoilPrice(IDeckCard deckCard)
	{
		return 0;
	}

	public bool IsUpgradeNotification(IDeckCard deckCard)
	{
		return false;
	}

	private bool CheckFoilPrice(IDeckCard deckCard)
	{
		return false;
	}
}
