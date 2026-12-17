using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck.Time
{
	public interface ITimeCheck
	{
		bool Check();
	}
	internal class ModuleTime : ITime, IModuleInitialize, IModule
	{
		private sealed class <>c__DisplayClass14_0
		{
			public DateTime timeUtc;

			public <>c__DisplayClass14_0()
			{
				throw null;
			}

			internal bool <UpdateTasks>b__0(ITimeModuleTask x)
			{
				throw null;
			}
		}

		private sealed class <GetInitTasks>d__15 : IEnumerable<UniTask>, IEnumerable, IEnumerator<UniTask>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private UniTask <>2__current;

			private int <>l__initialThreadId;

			public ModuleTime <>4__this;

			private CancellationToken cancellationToken;

			public CancellationToken <>3__cancellationToken;

			private UpdateEverySecondContext <context>5__2;

			private IUpdateEverySecondSubTask[] <>7__wrap2;

			private int <>7__wrap3;

			UniTask IEnumerator<UniTask>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetInitTasks>d__15(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<UniTask> IEnumerable<UniTask>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateDataTime>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleTime <>4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateTasks>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DateTime timeUtc;

			public ModuleTime <>4__this;

			private <>c__DisplayClass14_0 <>8__1;

			public CancellationToken cancellationToken;

			private List<ITimeModuleTask>.Enumerator <>7__wrap1;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly List<ITimeModuleTask> _timeModuleTasks;

		private IFeatureApplication _featureApplication;

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public DateTime TimeLocal
		{
			get
			{
				throw null;
			}
		}

		public DateTime TimeUtc
		{
			get
			{
				throw null;
			}
		}

		public void OnInitialize()
		{
			throw null;
		}

		public void AddTask(ITimeModuleTask timeModuleTask)
		{
			throw null;
		}

		public void RemoveTask(ITimeModuleTask timeModuleTask)
		{
			throw null;
		}

		public UniTask ForceUpdate(DateTime time, CancellationToken cancellationToken)
		{
			throw null;
		}

		public UniTask InitData(CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask UpdateDataTime(CancellationToken cancellationToken)
		{
			throw null;
		}

		private UniTask UpdateTasks(DateTime timeUtc, CancellationToken cancellationToken)
		{
			throw null;
		}

		private IEnumerable<UniTask> GetInitTasks(CancellationToken cancellationToken)
		{
			throw null;
		}

		public ModuleTime()
		{
			throw null;
		}
	}
	public class DungeonsCheckStateSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		private bool IdDungeonsCheckState(DateTime time)
		{
			throw null;
		}

		private bool IdUpdateDungeonTimers(IDataModelProgressDungeon progress, DateTime now)
		{
			throw null;
		}

		public DungeonsCheckStateSubTask()
		{
			throw null;
		}
	}
	public struct UpdateEverySecondContext
	{
		public IGameTime gameTime;

		public DateTime time;

		public IDataPlayer playerData;

		public IConfig config;

		public CancellationToken cancellationToken;
	}
	public interface IUpdateEverySecondSubTask
	{
		bool Check(UpdateEverySecondContext context);

		UniTask Execute(UpdateEverySecondContext context);
	}
	public class RefreshMarketLootSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public RefreshMarketLootSubTask()
		{
			throw null;
		}
	}
	public class UpdateArenaSubTask : IUpdateEverySecondSubTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public UpdateEverySecondContext context;

			private DateTime <timeRanking>5__2;

			private UniTask<DataRequestArenaSeasonStart>.Awaiter <>u__1;

			private UniTask<DataRequestArenaSeasonComplete>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UpdateArenaSubTask()
		{
			throw null;
		}
	}
	public class UpdateCircleTimerSubTask : IUpdateEverySecondSubTask
	{
		private sealed class <CreateUpdateTimersRequest>d__4 : IEnumerable<DataRequestUpdateCircleTimer>, IEnumerable, IEnumerator<DataRequestUpdateCircleTimer>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private DataRequestUpdateCircleTimer <>2__current;

			private int <>l__initialThreadId;

			public UpdateCircleTimerSubTask <>4__this;

			private DateTime time;

			public DateTime <>3__time;

			private List<TimersType>.Enumerator <>7__wrap1;

			DataRequestUpdateCircleTimer IEnumerator<DataRequestUpdateCircleTimer>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <CreateUpdateTimersRequest>d__4(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<DataRequestUpdateCircleTimer> IEnumerable<DataRequestUpdateCircleTimer>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private readonly List<TimersType> _timersTypesForUpdate;

		public static bool IsUpdateCircleTimer(TimersType timersType, DateTime serverTime)
		{
			throw null;
		}

		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		private IEnumerable<DataRequestUpdateCircleTimer> CreateUpdateTimersRequest(DateTime time)
		{
			throw null;
		}

		public UpdateCircleTimerSubTask()
		{
			throw null;
		}
	}
	public class UpdateCodexSubTask : IUpdateEverySecondSubTask
	{
		private readonly IFeatureCodex _featureCodex;

		public UpdateCodexSubTask(IFeatureCodex featureCodex)
		{
			throw null;
		}

		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		private bool <Check>b__2_0(IDataModelCard c)
		{
			throw null;
		}
	}
	public class UpdateFuseSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		private bool IsUpdateFuse(DateTime time)
		{
			throw null;
		}

		public UpdateFuseSubTask()
		{
			throw null;
		}
	}
	public class UpdateGuildFragmentsHelpSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UpdateGuildFragmentsHelpSubTask()
		{
			throw null;
		}
	}
	public class UpdateGuildLegendarySundayEventSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UpdateGuildLegendarySundayEventSubTask()
		{
			throw null;
		}
	}
	public class UpdateGuildShopSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UpdateGuildShopSubTask()
		{
			throw null;
		}
	}
	public class UpdateLettersSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UpdateLettersSubTask()
		{
			throw null;
		}
	}
	public class UpdateLiveOpsSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UpdateLiveOpsSubTask()
		{
			throw null;
		}
	}
	public class UpdateMissionsSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UpdateMissionsSubTask()
		{
			throw null;
		}
	}
	public class UpdateOffersSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		private bool CheckActiveOffers()
		{
			throw null;
		}

		public UpdateOffersSubTask()
		{
			throw null;
		}
	}
	public class UpdateResourceTimersSubTask : IUpdateEverySecondSubTask
	{
		private sealed class <GetUpdateResourceTimersData>d__3 : IEnumerable<UpdateResourceTimerRequestData>, IEnumerable, IEnumerator<UpdateResourceTimerRequestData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private UpdateResourceTimerRequestData <>2__current;

			private int <>l__initialThreadId;

			private DateTime serverTime;

			public DateTime <>3__serverTime;

			private IEnumerator<ResourceTimerData> <>7__wrap1;

			UpdateResourceTimerRequestData IEnumerator<UpdateResourceTimerRequestData>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetUpdateResourceTimersData>d__3(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<UpdateResourceTimerRequestData> IEnumerable<UpdateResourceTimerRequestData>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private readonly List<UpdateResourceTimerRequestData> _updateResourceTimerRequestData;

		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		private IEnumerable<UpdateResourceTimerRequestData> GetUpdateResourceTimersData(DateTime serverTime)
		{
			throw null;
		}

		public UpdateResourceTimersSubTask()
		{
			throw null;
		}
	}
	public class UpdateShopPacksSubTask : IUpdateEverySecondSubTask
	{
		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UpdateShopPacksSubTask()
		{
			throw null;
		}
	}
	public class UpdateSubscriptionSubTask : IUpdateEverySecondSubTask
	{
		private readonly IFeatureSubscribe _featureSubscribe;

		private IConfigSubscription _configSubscription;

		public UpdateSubscriptionSubTask(IFeatureSubscribe featureSubscribe)
		{
			throw null;
		}

		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}
	}
	public class UpdateXpBoostShowPopUpTimerSubTask : IUpdateEverySecondSubTask
	{
		private readonly IXPBoostFeature _xpBoostFeature;

		public UpdateXpBoostShowPopUpTimerSubTask(IXPBoostFeature xpBoostFeature)
		{
			throw null;
		}

		public bool Check(UpdateEverySecondContext context)
		{
			throw null;
		}

		public UniTask Execute(UpdateEverySecondContext context)
		{
			throw null;
		}
	}
	internal class UpdateEverySecondTask : ITimeModuleTask, ITimeModuleSubTask
	{
		[StructLayout((LayoutKind)3)]
		private struct <Execute>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public DateTime timeUtc;

			public CancellationToken cancellationToken;

			public UpdateEverySecondTask <>4__this;

			private UpdateEverySecondContext <context>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly List<IUpdateEverySecondSubTask> _subTasks;

		private readonly List<UniTask> _tasks;

		public DateTime Time
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public UpdateEverySecondTask(DateTime startTime = default(DateTime))
		{
			throw null;
		}

		public UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
}
