using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Time;

internal class ModuleTime : ITime, IModuleInitialize, IModule
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public DateTime timeUtc;

		internal bool _003CUpdateTasks_003Eb__0(ITimeModuleTask x)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetInitTasks_003Ed__15 : IEnumerable<UniTask>, IEnumerable, IEnumerator<UniTask>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UniTask _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ModuleTime _003C_003E4__this;

		private CancellationToken cancellationToken;

		public CancellationToken _003C_003E3__cancellationToken;

		private UpdateEverySecondContext _003Ccontext_003E5__2;

		private IUpdateEverySecondSubTask[] _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		UniTask IEnumerator<UniTask>.Current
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
		public _003CGetInitTasks_003Ed__15(int _003C_003E1__state)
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
		IEnumerator<UniTask> IEnumerable<UniTask>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateDataTime_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleTime _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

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
	private struct _003CUpdateTasks_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DateTime timeUtc;

		public ModuleTime _003C_003E4__this;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		public CancellationToken cancellationToken;

		private List<ITimeModuleTask>.Enumerator _003C_003E7__wrap1;

		private UniTask.Awaiter _003C_003Eu__1;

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

	private readonly List<ITimeModuleTask> _timeModuleTasks;

	private IFeatureApplication _featureApplication;

	public int Order => 0;

	public DateTime TimeLocal => default;

	public DateTime TimeUtc => default;

	public void OnInitialize()
	{
	}

	public void AddTask(ITimeModuleTask timeModuleTask)
	{
	}

	public void RemoveTask(ITimeModuleTask timeModuleTask)
	{
	}

	public UniTask ForceUpdate(DateTime time, CancellationToken cancellationToken)
	{
		return default;
	}

	public UniTask InitData(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpdateDataTime_003Ed__13))]
	private UniTask UpdateDataTime(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpdateTasks_003Ed__14))]
	private UniTask UpdateTasks(DateTime timeUtc, CancellationToken cancellationToken)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CGetInitTasks_003Ed__15))]
	private IEnumerable<UniTask> GetInitTasks(CancellationToken cancellationToken)
	{
		return null;
	}
}
