using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.Data;

internal class DataHandlerTempleRaidingInitState : DataHandlerBase<DataRequestTempleRaidingInitState, DataResultTempleRaidingInitState>
{
	[CompilerGenerated]
	private sealed class _003CGetItems_003Ed__3 : IEnumerable<RectInt>, IEnumerable, IEnumerator<RectInt>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private RectInt _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Vector2Int[] positions;

		public Vector2Int[] _003C_003E3__positions;

		private Vector2Int[] size;

		public Vector2Int[] _003C_003E3__size;

		private int _003Clength_003E5__2;

		private int _003Ci_003E5__3;

		RectInt IEnumerator<RectInt>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CGetItems_003Ed__3(int _003C_003E1__state)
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<RectInt> IEnumerable<RectInt>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	protected override bool HandleRequest(DataRequestTempleRaidingInitState request, IDataRequestContext context)
	{
		return false;
	}

	private void ApplyReward(DataRequestTempleRaidingInitState request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random, IGameTime time)
	{
	}

	private void GenerateNextStage(DataRequestTempleRaidingInitState request, IDataRequestContext context, IConfigTempleRaiding templeConfig, IGameRandom random)
	{
	}

	[IteratorStateMachine(typeof(_003CGetItems_003Ed__3))]
	private IEnumerable<RectInt> GetItems(Vector2Int[] positions, Vector2Int[] size)
	{
		return null;
	}
}
