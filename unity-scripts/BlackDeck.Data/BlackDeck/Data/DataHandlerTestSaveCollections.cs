using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Data;

internal class DataHandlerTestSaveCollections : DataHandlerAsyncBase<DataRequestTestSaveCollections, DataResultTestSaveCollections>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHandleRequest_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IDataRequestContext context;

		public DataRequestTestSaveCollections request;

		public CancellationToken token;

		public DataHandlerTestSaveCollections _003C_003E4__this;

		private DataPlayer _003CplayerData_003E5__2;

		private List<(IDataRequest request, Dictionary<string, string> collectionsJson)>.Enumerator _003C_003E7__wrap2;

		private (IDataRequest request, Dictionary<string, string> collectionsJson) _003CrequestData_003E5__4;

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

	[AsyncStateMachine(typeof(_003CHandleRequest_003Ed__0))]
	protected override UniTask<bool> HandleRequest(DataRequestTestSaveCollections request, IDataRequestContext context, CancellationToken token)
	{
		return default;
	}

	private void DispatchEvents(IDataRequest request)
	{
	}

	private void CompareResources(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private void CompareStatistics(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private void CompareTimers(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private void CompareCards(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private void CompareEquipments(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private void CompareGods(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private void CompareArena(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private void CompareTraits(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private void CompareMissions(IReadOnlyDictionary<string, Collection> inputCollections, IReadOnlyDictionary<string, Collection> playerCollections, string requestId)
	{
	}

	private T GetData<T>(Collection collection, string key) where T : notnull
	{
		return default;
	}
}
