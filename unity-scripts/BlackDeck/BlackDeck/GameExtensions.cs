using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck;

public static class GameExtensions
{
	[CompilerGenerated]
	private sealed class _003CSelectEquipments_003Ed__4 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IDataModelItem _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<IDataModelItem> items;

		public IEnumerable<IDataModelItem> _003C_003E3__items;

		private IEnumerator<IDataModelItem> _003C_003E7__wrap1;

		IDataModelItem IEnumerator<IDataModelItem>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSelectEquipments_003Ed__4(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IDataModelItem> IEnumerable<IDataModelItem>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CSelectEquipmentsByRarity_003Ed__5 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IDataModelItem _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<IDataModelItem> items;

		public IEnumerable<IDataModelItem> _003C_003E3__items;

		private EquipmentRarity rarity;

		public EquipmentRarity _003C_003E3__rarity;

		private IEnumerator<IDataModelItem> _003C_003E7__wrap1;

		IDataModelItem IEnumerator<IDataModelItem>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSelectEquipmentsByRarity_003Ed__5(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IDataModelItem> IEnumerable<IDataModelItem>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static List<string> NormalizeTags(this IEnumerable<string> tags, IBattleCard owner, IBattleCard source)
	{
		return null;
	}

	public static IReadOnlyList<IAbilitiesTargetTags> NormalizeTags(this IReadOnlyList<IAbilitiesTargetTags> abilitiesTargetTags, IBattleCard owner, IBattleCard source)
	{
		return null;
	}

	public static bool IsContain(this IDataModelItem item, ConfigEnums.GameItemType type)
	{
		return false;
	}

	public static int GetItemsAmount(this IEnumerable<IDataModelItem> items, ConfigEnums.GameItemType type)
	{
		return 0;
	}

	[IteratorStateMachine(typeof(_003CSelectEquipments_003Ed__4))]
	public static IEnumerable<IDataModelItem> SelectEquipments(this IEnumerable<IDataModelItem> items)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CSelectEquipmentsByRarity_003Ed__5))]
	public static IEnumerable<IDataModelItem> SelectEquipmentsByRarity(this IEnumerable<IDataModelItem> items, EquipmentRarity rarity)
	{
		return null;
	}
}
