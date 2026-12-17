using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Data;

internal class UnEquipCardAllHandler : DataHandlerAsyncBase<UnEquipCardAllRequest, UnEquipCardAllResult>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHandleRequest_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IDataRequestContext context;

		public UnEquipCardAllRequest request;

		public UnEquipCardAllHandler _003C_003E4__this;

		public CancellationToken token;

		private DataPlayer _003Cplayer_003E5__2;

		private Dictionary<string, DataModelDeck>.Enumerator _003C_003E7__wrap2;

		private UniTask.Awaiter _003C_003Eu__1;

		private EquipUnEquipSlotSparringPitRequest _003CupdateRequest_003E5__4;

		private int _003Ci_003E5__5;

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
	private struct _003CUnEquipInDeck_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataModelDeck deck;

		public UnEquipCardAllRequest request;

		public string deckSId;

		public bool isFrozenDeck;

		public IDataRequestContext context;

		public CancellationToken token;

		private List<string>.Enumerator _003C_003E7__wrap1;

		private DeckEquipUnEquipRequest _003CupdateRequest_003E5__3;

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
	private struct _003CUnEquipInDeckGods_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataModelDeck deck;

		public UnEquipCardAllRequest request;

		public string deckSId;

		public IDataRequestContext context;

		public CancellationToken token;

		private GodsDeckEquipUnEquipRequest _003CupdateRequest_003E5__2;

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
	protected override UniTask<bool> HandleRequest(UnEquipCardAllRequest request, IDataRequestContext context, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUnEquipInDeck_003Ed__1))]
	private UniTask UnEquipInDeck(string deckSId, DataModelDeck deck, UnEquipCardAllRequest request, bool isFrozenDeck, IDataRequestContext context, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUnEquipInDeckGods_003Ed__2))]
	private UniTask UnEquipInDeckGods(string deckSId, DataModelDeck deck, UnEquipCardAllRequest request, IDataRequestContext context, CancellationToken token)
	{
		return default;
	}
}
