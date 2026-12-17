using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureSubscribe : FeatureBase, IFeatureSubscribe, IFeature
{
	[CompilerGenerated]
	private sealed class _003CGetActiveSubscriptions_003Ed__31 : IEnumerable<IConfigSubscription>, IEnumerable, IEnumerator<IConfigSubscription>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IConfigSubscription _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FeatureSubscribe _003C_003E4__this;

		private IEnumerator<string> _003C_003E7__wrap1;

		IConfigSubscription IEnumerator<IConfigSubscription>.Current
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
		public _003CGetActiveSubscriptions_003Ed__31(int _003C_003E1__state)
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
		IEnumerator<IConfigSubscription> IEnumerable<IConfigSubscription>.GetEnumerator()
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
	private sealed class _003CGetAllSubscriptionProducts_003Ed__32 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FeatureSubscribe _003C_003E4__this;

		private IEnumerator<IConfigSubscription> _003C_003E7__wrap1;

		private IConfigSubscription _003Csubscription_003E5__3;

		string IEnumerator<string>.Current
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
		public _003CGetAllSubscriptionProducts_003Ed__32(int _003C_003E1__state)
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
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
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
	private struct _003CPurchaseSubscribe_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureSubscribe _003C_003E4__this;

		public string purchaseId;

		private bool _003CisSubscribe_003E5__2;

		private CancellationToken _003Ctoken_003E5__3;

		private PurchaseResult _003Cresult_003E5__4;

		private UniTask<PurchaseResult>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private struct _003CRestoreSubscribe_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureSubscribe _003C_003E4__this;

		public CancellationToken token;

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
	private struct _003CServerSubscriptionData_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public FeatureSubscribe _003C_003E4__this;

		private string _003Cerror_003E5__2;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultSubscriptions>>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private Action m_OnSubscribeChanged;

	private readonly HashSet<string> _networkSubscriptions;

	private IFeatureIAP _featureIAP;

	private IFeatureApplication _featureApplication;

	private Dictionary<string, IConfigSubscription> _subscriptionByProductIdMap;

	private List<IConfigSubscription> _subscriptions;

	private bool _isActiveSubscriptionDirty;

	private IConfigSubscription _activeSubscription;

	private Dictionary<string, IConfigSubscription> SubscriptionByProductIdMap => null;

	public IReadOnlyList<IConfigSubscription> Subscriptions => null;

	public bool IsSubscribe => false;

	public bool IsCanceled => false;

	public event Action OnSubscribeChanged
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

	public void Initialize()
	{
	}

	public override void OnInitialized()
	{
	}

	public void UpdateSubscriptionState()
	{
	}

	public void RestoreSubscribe()
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseSubscribe_003Ed__22))]
	public UniTask<bool> PurchaseSubscribe(string purchaseId)
	{
		return default;
	}

	public void CancelSubscribe()
	{
	}

	public bool TryGetSubscriptionConfigByProductId(string productId, out IConfigSubscription configSubscription)
	{
		configSubscription = null;
		return false;
	}

	public bool TryGetActiveSubscription(out IConfigSubscription configSubscription)
	{
		configSubscription = null;
		return false;
	}

	public bool IsSubscriptionActive(string subscriptionId)
	{
		return false;
	}

	public void OpenSubscriptionSelector(ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately)
	{
	}

	public void OpenSubscriptionSelector(string subscriptionId, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately)
	{
	}

	public int GetActivePurchaseOption(IConfigSubscription configSubscription)
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CRestoreSubscribe_003Ed__30))]
	private UniTask RestoreSubscribe(CancellationToken token)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CGetActiveSubscriptions_003Ed__31))]
	private IEnumerable<IConfigSubscription> GetActiveSubscriptions()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetAllSubscriptionProducts_003Ed__32))]
	private IEnumerable<string> GetAllSubscriptionProducts()
	{
		return null;
	}

	private void UpdateStatistic()
	{
	}

	private void ClearRewardCache()
	{
	}

	private void SetSubscriptionPlayerData(IConfigSubscription activeSubscription)
	{
	}

	private bool TryGetActiveSubscriptionFromPlayerData(out IConfigSubscription configSubscription)
	{
		configSubscription = null;
		return false;
	}

	[AsyncStateMachine(typeof(_003CServerSubscriptionData_003Ed__37))]
	private UniTask ServerSubscriptionData(CancellationToken token)
	{
		return default;
	}
}
