using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateCircleTimerSubTask : IUpdateEverySecondSubTask
{
	[CompilerGenerated]
	private sealed class _003CCreateUpdateTimersRequest_003Ed__4 : IEnumerable<DataRequestUpdateCircleTimer>, IEnumerable, IEnumerator<DataRequestUpdateCircleTimer>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private DataRequestUpdateCircleTimer _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public UpdateCircleTimerSubTask _003C_003E4__this;

		private DateTime time;

		public DateTime _003C_003E3__time;

		private List<TimersType>.Enumerator _003C_003E7__wrap1;

		DataRequestUpdateCircleTimer IEnumerator<DataRequestUpdateCircleTimer>.Current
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
		public _003CCreateUpdateTimersRequest_003Ed__4(int _003C_003E1__state)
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
		IEnumerator<DataRequestUpdateCircleTimer> IEnumerable<DataRequestUpdateCircleTimer>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly List<TimersType> _timersTypesForUpdate;

	public static bool IsUpdateCircleTimer(TimersType timersType, DateTime serverTime)
	{
		return false;
	}

	public bool Check(UpdateEverySecondContext context)
	{
		return false;
	}

	public UniTask Execute(UpdateEverySecondContext context)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CCreateUpdateTimersRequest_003Ed__4))]
	private IEnumerable<DataRequestUpdateCircleTimer> CreateUpdateTimersRequest(DateTime time)
	{
		return null;
	}
}
