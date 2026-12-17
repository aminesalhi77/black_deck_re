using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureEquipmentCollection : FeatureBase, IFeatureEquipmentCollection, IFeature
{
	private sealed class AutoEquipmentSet
	{
		private class DataModelEquipmentComparer : IEqualityComparer<IDataModelEquipment>
		{
			public bool Equals(IDataModelEquipment x, IDataModelEquipment y)
			{
				return false;
			}

			public int GetHashCode(IDataModelEquipment obj)
			{
				return 0;
			}
		}

		private readonly List<IDataModelEquipment>[] _equipments;

		private readonly List<IDataModelEquipment> _equipmentsBests;

		private readonly Dictionary<IDataModelEquipment, float> _scoreCache;

		private IDeckCard Card { get; set; }

		public IConfigSetEquipment ConfigSet { get; private set; }

		public float Score { get; private set; }

		public IReadOnlyList<IDataModelEquipment> EquipmentsBest => null;

		public void Setup(IConfigSetEquipment configSet, IDeckCard card)
		{
		}

		public void Clear()
		{
		}

		public void UpdateScore(bool fullSet, IReadOnlyList<IDataModelEquipment> selectedEquipments)
		{
		}

		public void SortEquipment(IReadOnlyList<IDataModelEquipment> selectedEquipments)
		{
		}

		public void AddEquipment([NotNull] IDataModelEquipment equipment)
		{
		}

		public void RemoveEquipment([NotNull] IDataModelEquipment equipment)
		{
		}

		private int ComparisonEquipment(IDataModelEquipment equipment0, IDataModelEquipment equipment1)
		{
			return 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAutoEquipEquipment_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string cardId;

		public FeatureEquipmentCollection _003C_003E4__this;

		public IReadOnlyList<IDataModelEquipment> autoEquipments;

		public ConfigEnums.EquipUnEquipEquipmentEventSource source;

		public CancellationToken token;

		private IDeckCard _003Ccard_003E5__2;

		private double _003CpowerBefore_003E5__3;

		private UniTask<EquipOrUnEquipEquipmentRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CAutoEquipEquipments_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyDictionary<string, IReadOnlyList<IDataModelEquipment>> cardsEquipments;

		public FeatureEquipmentCollection _003C_003E4__this;

		public ConfigEnums.EquipUnEquipEquipmentEventSource source;

		public CancellationToken token;

		private Dictionary<IDeckCard, IReadOnlyList<ulong>> _003CequipEquipments_003E5__2;

		private UniTask<EquipOrUnEquipEquipmentsRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CEquipUnEquipEquipment_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDataModelEquipment equipID;

		public IDataModelEquipment unEquipID;

		public string cardId;

		public bool isDestroy;

		public FeatureEquipmentCollection _003C_003E4__this;

		private UniTask<EquipOrUnEquipEquipmentRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CUnEquipAllEquipment_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDeckCard card;

		public CancellationToken token;

		private UniTask<EquipOrUnEquipEquipmentRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CUndoAutoEquipEquipment_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string cardId;

		public FeatureEquipmentCollection _003C_003E4__this;

		public ConfigEnums.EquipUnEquipEquipmentEventSource source;

		public CancellationToken token;

		private IDeckCard _003Ccard_003E5__2;

		private double _003CpowerBefore_003E5__3;

		private UniTask<EquipOrUnEquipEquipmentRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CUndoAutoEquipEquipments_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<string> cardIds;

		public FeatureEquipmentCollection _003C_003E4__this;

		public ConfigEnums.EquipUnEquipEquipmentEventSource source;

		public CancellationToken token;

		private Dictionary<IDeckCard, IReadOnlyList<ulong>> _003CequipEquipments_003E5__2;

		private UniTask<EquipOrUnEquipEquipmentsRequest>.Awaiter _003C_003Eu__1;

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
	private Action<IReadOnlyList<IDataModelEquipment>, IReadOnlyList<IDataModelEquipment>, string, bool, ConfigEnums.EquipUnEquipEquipmentEventSource> m_OnEquipUnEquipEquipmentChanged;

	[CompilerGenerated]
	private Action m_OnSellEquipments;

	[CompilerGenerated]
	private Action<IDataModelEquipment> m_OnRemovedNewBadgeChanged;

	private readonly Dictionary<string, IList<IDataModelEquipment>> _previousEquipments;

	private IFeatureCardCollection _featureCardCollection;

	private bool _isBlockedResetAutoEquipUndo;

	private readonly Comparison<AutoEquipmentSet> _scoreComparison;

	private AutoEquipmentSet[]? _setsCache;

	public int FreeSlots => 0;

	public bool IsFullSlots => false;

	public IReadOnlyCollection<IDataModelEquipment> Equipments => null;

	public event Action<IReadOnlyList<IDataModelEquipment>, IReadOnlyList<IDataModelEquipment>, string, bool, ConfigEnums.EquipUnEquipEquipmentEventSource> OnEquipUnEquipEquipmentChanged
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

	public event Action OnSellEquipments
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

	public event Action<IDataModelEquipment> OnRemovedNewBadgeChanged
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

	private void InvokeEquipUnEquipEquipmentChanged(IEventBase eventBase)
	{
	}

	private void InvokeSellEquipments()
	{
	}

	private void InvokeOnRemovedNewBadgeChanged(IEventBase eventBase)
	{
	}

	public void RemoveNewEquipmentBadge(IDataModelEquipment equipment)
	{
	}

	[AsyncStateMachine(typeof(_003CEquipUnEquipEquipment_003Ed__24))]
	public UniTask EquipUnEquipEquipment(IDataModelEquipment? equipID, IDataModelEquipment? unEquipID, string cardId, bool isDestroy)
	{
		return default;
	}

	private void RemoveExistEquipment(IDataModelEquipment? equipment)
	{
	}

	[AsyncStateMachine(typeof(_003CUndoAutoEquipEquipment_003Ed__26))]
	public UniTask UndoAutoEquipEquipment(string cardId, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUndoAutoEquipEquipments_003Ed__27))]
	public UniTask UndoAutoEquipEquipments(IReadOnlyList<string> cardIds, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token)
	{
		return default;
	}

	public void ResetAutoEquipUndo()
	{
	}

	public void ResetAutoEquipUndo(string cardId)
	{
	}

	public bool CanAutoEquipUndo(string cardId)
	{
		return false;
	}

	private IReadOnlyList<IDataModelEquipment> FindAutoEquipCards(IDeckCard card, IReadOnlyCollection<IDataModelEquipment> equipments)
	{
		return null;
	}

	public bool CanAutoEquipBest(string cardId, out IReadOnlyList<IDataModelEquipment> autoEquipments)
	{
		autoEquipments = null;
		return false;
	}

	public bool CanAutoEquipBestInEmptySlots(IReadOnlyList<string> cardIds, out Dictionary<string, IReadOnlyList<IDataModelEquipment>> autoEquipments)
	{
		autoEquipments = null;
		return false;
	}

	[AsyncStateMachine(typeof(_003CAutoEquipEquipment_003Ed__37))]
	public UniTask AutoEquipEquipment(string cardId, IReadOnlyList<IDataModelEquipment> autoEquipments, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CAutoEquipEquipments_003Ed__38))]
	public UniTask AutoEquipEquipments(IReadOnlyDictionary<string, IReadOnlyList<IDataModelEquipment>> cardsEquipments, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token)
	{
		return default;
	}

	public IReadOnlyList<IConfigSetEquipment> GetAllSetsInfo()
	{
		return null;
	}

	public IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card)
	{
		return null;
	}

	public IReadOnlyList<(string, List<IDataModelEquipment>)> GetAllSetsEquipmentsInCard(IDeckCard card)
	{
		return null;
	}

	public IConfigSetEquipment GetSetConfig(string setId)
	{
		return null;
	}

	public bool IsCardSlotUnLocked(IDeckCard card, EquipmentSlot slot)
	{
		return false;
	}

	public IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(string cardId)
	{
		return null;
	}

	public IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(IDeckCard card)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnEquipAllEquipment_003Ed__46))]
	public UniTask UnEquipAllEquipment(IDeckCard card, CancellationToken token)
	{
		return default;
	}

	public int GetSellPriceEquipment(IDataModelEquipment equipment)
	{
		return 0;
	}

	public void SellEquipments(List<IDataModelEquipment> equipments)
	{
	}

	public bool IsNotStackSetEffects(IDeckCard card, IDataModelEquipment equipment, out string tag)
	{
		tag = null;
		return false;
	}

	public bool IsNotHeroSetEffects(IDeckCard card, string tag)
	{
		return false;
	}

	public string GetAttributeShortName(IDataModelEquipment equipment, IDataModelEquipmentAttribute attribute)
	{
		return null;
	}

	public string GetIconName(IDataModelEquipment dataEquipment)
	{
		return null;
	}

	public string GetSetIconName(IDataModelEquipment dataEquipment)
	{
		return null;
	}

	public Color GetSetColor(IDataModelEquipment dataEquipment)
	{
		return default;
	}

	public string GetSetName(IDataModelEquipment dataEquipment)
	{
		return null;
	}
}
