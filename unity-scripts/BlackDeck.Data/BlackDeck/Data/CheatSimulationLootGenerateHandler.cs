using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck.Data;

internal sealed class CheatSimulationLootGenerateHandler : DataHandlerBase<CheatSimulationLootGenerateRequest, CheatSimulationLootGenerateResult>
{
	[CompilerGenerated]
	private sealed class _003CGetLoot_003Ed__2 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IDataModelItem _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<IDataModelItem> loot;

		public IEnumerable<IDataModelItem> _003C_003E3__loot;

		private IEnumerator<IDataModelItem> _003C_003E7__wrap1;

		private IEnumerator<IDataModelItem> _003C_003E7__wrap2;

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
		public _003CGetLoot_003Ed__2(int _003C_003E1__state)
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

		private void _003C_003Em__Finally2()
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

	protected override bool HandleRequest(CheatSimulationLootGenerateRequest request, IDataRequestContext context)
	{
		return false;
	}

	private Dictionary<string, int> GenerateLoot(IGameItemGroup group, int amount, int rank, IGameRandom random)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetLoot_003Ed__2))]
	private IEnumerable<IDataModelItem> GetLoot(IEnumerable<IDataModelItem> loot)
	{
		return null;
	}

	private string DataModelItemToString(IDataModelItem item)
	{
		return null;
	}
}
