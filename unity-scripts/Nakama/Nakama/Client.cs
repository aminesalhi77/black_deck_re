using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Nakama;

public class Client : IClient
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass100_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public List<ApiReadStorageObjectId> objects;

		public CancellationToken canceller;

		internal Task<IApiStorageObjects> _003CReadStorageObjectsAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass101_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public string payload;

		public CancellationToken canceller;

		internal Task<IApiRpc> _003CRpcAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass107_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public Dictionary<string, string> vars;

		public CancellationToken canceller;

		internal Task<IApiSession> _003CSessionRefreshAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass109_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		internal Task _003CUnlinkAppleAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass110_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public CancellationToken canceller;

		internal Task _003CUnlinkCustomAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass111_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public CancellationToken canceller;

		internal Task _003CUnlinkDeviceAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass113_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		internal Task _003CUnlinkFacebookAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass115_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		internal Task _003CUnlinkGoogleAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass117_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string avatarUrl;

		public string displayName;

		public string langTag;

		public string location;

		public string timezone;

		public string username;

		public CancellationToken canceller;

		internal Task _003CUpdateAccountAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass126_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public List<ApiWriteStorageObject> writes;

		public CancellationToken canceller;

		internal Task<IApiStorageObjectAcks> _003CWriteStorageObjectsAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass59_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public IEnumerable<string> ids;

		public CancellationToken canceller;

		internal Task _003CDeleteNotificationsAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass64_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public CancellationToken canceller;

		internal Task<IApiAccount> _003CGetAccountAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass73_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		internal Task _003CLinkAppleAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass74_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public CancellationToken canceller;

		internal Task _003CLinkCustomAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass75_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public CancellationToken canceller;

		internal Task _003CLinkDeviceAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass77_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public bool? import;

		public CancellationToken canceller;

		internal Task _003CLinkFacebookAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass79_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		internal Task _003CLinkGoogleAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass82_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string channelId;

		public int limit;

		public bool forward;

		public string cursor;

		public CancellationToken canceller;

		internal Task<IApiChannelMessageList> _003CListChannelMessagesAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass89_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public int limit;

		public string cacheableCursor;

		public CancellationToken canceller;

		internal Task<IApiNotificationList> _003CListNotificationsAsync_003Eb__0()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass92_0
	{
		public Client _003C_003E4__this;

		public ISession session;

		public string cursor;

		public int limit;

		public CancellationToken canceller;

		internal Task<IApiSubscriptionList> _003CListSubscriptionsAsync_003Eb__0()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAuthenticateAppleAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public string token;

		public Dictionary<string, string> vars;

		public bool create;

		public string username;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private TaskAwaiter<IApiSession> _003C_003Eu__1;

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
	private struct _003CAuthenticateCustomAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public string id;

		public Dictionary<string, string> vars;

		public bool create;

		public string username;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private TaskAwaiter<IApiSession> _003C_003Eu__1;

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
	private struct _003CAuthenticateDeviceAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public string id;

		public Dictionary<string, string> vars;

		public bool create;

		public string username;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private TaskAwaiter<IApiSession> _003C_003Eu__1;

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
	private struct _003CAuthenticateFacebookAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public string token;

		public Dictionary<string, string> vars;

		public bool create;

		public string username;

		public bool import;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private TaskAwaiter<IApiSession> _003C_003Eu__1;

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
	private struct _003CAuthenticateGoogleAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public string token;

		public Dictionary<string, string> vars;

		public bool create;

		public string username;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private TaskAwaiter<IApiSession> _003C_003Eu__1;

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
	private struct _003CDeleteNotificationsAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public IEnumerable<string> ids;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass59_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CGetAccountAsync_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiAccount> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass64_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter<IApiAccount> _003C_003Eu__2;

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
	private struct _003CLinkAppleAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass73_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CLinkCustomAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass74_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CLinkDeviceAsync_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass75_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CLinkFacebookAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public bool? import;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass77_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CLinkGoogleAsync_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass79_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CListChannelMessagesAsync_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiChannelMessageList> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string channelId;

		public int limit;

		public bool forward;

		public string cursor;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass82_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter<IApiChannelMessageList> _003C_003Eu__2;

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
	private struct _003CListNotificationsAsync_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiNotificationList> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public int limit;

		public string cacheableCursor;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass89_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter<IApiNotificationList> _003C_003Eu__2;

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
	private struct _003CListSubscriptionsAsync_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSubscriptionList> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string cursor;

		public int limit;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass92_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter<IApiSubscriptionList> _003C_003Eu__2;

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
	private struct _003CReadStorageObjectsAsync_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiStorageObjects> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass100_0 _003C_003E8__1;

		public IApiReadStorageObjectId[] ids;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter<IApiStorageObjects> _003C_003Eu__2;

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
	private struct _003CRpcAsync_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiRpc> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public string payload;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass101_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter<IApiRpc> _003C_003Eu__2;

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
	private struct _003CSessionRefreshAsync_003Ed__107 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public Dictionary<string, string> vars;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass107_0 _003C_003E8__1;

		private TaskAwaiter<IApiSession> _003C_003Eu__1;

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
	private struct _003CUnlinkAppleAsync_003Ed__109 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass109_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CUnlinkCustomAsync_003Ed__110 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass110_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CUnlinkDeviceAsync_003Ed__111 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string id;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass111_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CUnlinkFacebookAsync_003Ed__113 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass113_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CUnlinkGoogleAsync_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string token;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass115_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CUpdateAccountAsync_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public string avatarUrl;

		public string displayName;

		public string langTag;

		public string location;

		public string timezone;

		public string username;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass117_0 _003C_003E8__1;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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
	private struct _003CWriteStorageObjectsAsync_003Ed__126 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiStorageObjectAcks> _003C_003Et__builder;

		public Client _003C_003E4__this;

		public ISession session;

		public CancellationToken canceller;

		public RetryConfiguration retryConfiguration;

		private _003C_003Ec__DisplayClass126_0 _003C_003E8__1;

		public IApiWriteStorageObject[] objects;

		private TaskAwaiter<ISession> _003C_003Eu__1;

		private TaskAwaiter<IApiStorageObjectAcks> _003C_003Eu__2;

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

	public static TimeSpan DefaultExpiredTimeSpan;

	[CompilerGenerated]
	private Action<ISession> ReceivedSessionUpdated;

	private readonly ApiClient _apiClient;

	private ILogger _logger;

	private readonly RetryInvoker _retryInvoker;

	public bool AutoRefreshSession { get; }

	public RetryConfiguration GlobalRetryConfiguration { get; set; }

	public string Host { get; }

	public ILogger Logger
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Port { get; }

	public string Scheme { get; }

	public string ServerKey { get; }

	public int Timeout
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Client(string scheme, string host, int port, string serverKey, IHttpAdapter adapter, bool autoRefreshSession = true)
	{
	}

	[AsyncStateMachine(typeof(_003CAuthenticateAppleAsync_003Ed__44))]
	public Task<ISession> AuthenticateAppleAsync(string token, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateCustomAsync_003Ed__45))]
	public Task<ISession> AuthenticateCustomAsync(string id, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateDeviceAsync_003Ed__46))]
	public Task<ISession> AuthenticateDeviceAsync(string id, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateFacebookAsync_003Ed__48))]
	public Task<ISession> AuthenticateFacebookAsync(string token, string username = null, bool create = true, bool import = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateGoogleAsync_003Ed__50))]
	public Task<ISession> AuthenticateGoogleAsync(string token, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeleteNotificationsAsync_003Ed__59))]
	public Task DeleteNotificationsAsync(ISession session, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetAccountAsync_003Ed__64))]
	public Task<IApiAccount> GetAccountAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkAppleAsync_003Ed__73))]
	public Task LinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkCustomAsync_003Ed__74))]
	public Task LinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkDeviceAsync_003Ed__75))]
	public Task LinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkFacebookAsync_003Ed__77))]
	public Task LinkFacebookAsync(ISession session, string token, bool? import = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkGoogleAsync_003Ed__79))]
	public Task LinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListChannelMessagesAsync_003Ed__82))]
	public Task<IApiChannelMessageList> ListChannelMessagesAsync(ISession session, string channelId, int limit = 1, bool forward = true, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListNotificationsAsync_003Ed__89))]
	public Task<IApiNotificationList> ListNotificationsAsync(ISession session, int limit = 1, string cacheableCursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListSubscriptionsAsync_003Ed__92))]
	public Task<IApiSubscriptionList> ListSubscriptionsAsync(ISession session, int limit, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReadStorageObjectsAsync_003Ed__100))]
	public Task<IApiStorageObjects> ReadStorageObjectsAsync(ISession session, IApiReadStorageObjectId[] ids = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRpcAsync_003Ed__101))]
	public Task<IApiRpc> RpcAsync(ISession session, string id, string payload, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task SessionLogoutAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task SessionLogoutAsync(string authToken, string refreshToken, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSessionRefreshAsync_003Ed__107))]
	public Task<ISession> SessionRefreshAsync(ISession session, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkAppleAsync_003Ed__109))]
	public Task UnlinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkCustomAsync_003Ed__110))]
	public Task UnlinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkDeviceAsync_003Ed__111))]
	public Task UnlinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkFacebookAsync_003Ed__113))]
	public Task UnlinkFacebookAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkGoogleAsync_003Ed__115))]
	public Task UnlinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUpdateAccountAsync_003Ed__117))]
	public Task UpdateAccountAsync(ISession session, string username, string displayName = null, string avatarUrl = null, string langTag = null, string location = null, string timezone = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWriteStorageObjectsAsync_003Ed__126))]
	public Task<IApiStorageObjectAcks> WriteStorageObjectsAsync(ISession session, IApiWriteStorageObject[] objects = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}
}
