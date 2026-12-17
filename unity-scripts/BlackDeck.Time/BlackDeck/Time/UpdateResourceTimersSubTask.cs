using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateResourceTimersSubTask : IUpdateEverySecondSubTask
{
	[CompilerGenerated]
	private sealed class _003CGetUpdateResourceTimersData_003Ed__3 : IEnumerable<UpdateResourceTimerRequestData>, IEnumerable, IEnumerator<UpdateResourceTimerRequestData>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UpdateResourceTimerRequestData _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private DateTime serverTime;

		public DateTime _003C_003E3__serverTime;

		private IEnumerator<ResourceTimerData> _003C_003E7__wrap1;

		UpdateResourceTimerRequestData IEnumerator<UpdateResourceTimerRequestData>.Current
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
		public _003CGetUpdateResourceTimersData_003Ed__3(int _003C_003E1__state)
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
		IEnumerator<UpdateResourceTimerRequestData> IEnumerable<UpdateResourceTimerRequestData>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly List<UpdateResourceTimerRequestData> _updateResourceTimerRequestData;

	public bool Check(UpdateEverySecondContext context)
	{
		return false;
	}

	public UniTask Execute(UpdateEverySecondContext context)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CGetUpdateResourceTimersData_003Ed__3))]
	private IEnumerable<UpdateResourceTimerRequestData> GetUpdateResourceTimersData(DateTime serverTime)
	{
		return null;
	}
}
