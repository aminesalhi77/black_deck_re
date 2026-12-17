using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureSparringPit : FeatureBase, IFeatureSparringPit, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLevelUpCardInSlot_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureSparringPit _003C_003E4__this;

		public int slotIndex;

		public IDeckCard card;

		private UniTask<LevelUpCardInSparringPitRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpgradeSlot_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int slotIndex;

		public FeatureSparringPit _003C_003E4__this;

		private UniTask<UpgradeSlotSparringPitRequest>.Awaiter _003C_003Eu__1;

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
	private Action m_OnUpgraded;

	[CompilerGenerated]
	private Action m_OnCardsChanged;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTimer _featureTimer;

	private DataFeatureSparringPit _dataFeatureSparringPit;

	public event Action OnUpgraded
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

	private void InvokeOnCardsChanged()
	{
	}

	private void InvokeOneUpgraded()
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public int GetSlotCount()
	{
		return 0;
	}

	public bool IsSlotUpgradeLocked(int slotIndex)
	{
		return false;
	}

	public IDeckCard GetSlotCard(int slotIndex)
	{
		return null;
	}

	private int GetSlotExp(int slotIndex, IDeckCard card)
	{
		return 0;
	}

	public float GetCardProgress(IDeckCard card)
	{
		return 0f;
	}

	public float GetSlotProgress(int slotIndex, IDeckCard card, out bool isLevelUpState)
	{
		isLevelUpState = default;
		return 0f;
	}

	public IDataModelSparringPitSlot GetSlot(int slotIndex)
	{
		return null;
	}

	public TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card)
	{
		return default;
	}

	public bool CheckSlotUpgrade(int slotIndex)
	{
		return false;
	}

	public int GetSlotUpgradePrice(int slotIndex)
	{
		return 0;
	}

	public int GetSlotMaxLevel()
	{
		return 0;
	}

	public int GetSlotSpeed(int slotIndex, IDeckCard card)
	{
		return 0;
	}

	public int GetSlotSpeedAfterUpgrade(int slotIndex, IDeckCard card)
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CUpgradeSlot_003Ed__26))]
	public UniTask UpgradeSlot(int slotIndex)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLevelUpCardInSlot_003Ed__27))]
	public UniTask LevelUpCardInSlot(int slotIndex, IDeckCard card)
	{
		return default;
	}

	public void EquipUnEquipCardInSlot(int slotIndex, IDeckCard card, Action callBack)
	{
	}

	public bool IsEquipCardAnySlot(IDeckCard card)
	{
		return false;
	}

	public int GetAlertCount()
	{
		return 0;
	}

	public void SendStartAnalytics()
	{
	}
}
