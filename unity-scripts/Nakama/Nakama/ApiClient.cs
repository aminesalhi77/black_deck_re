using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Nakama;

internal class ApiClient
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAuthenticateAppleAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSession> _003C_003Et__builder;

		public ApiAccountApple account;

		public bool? create;

		public string username;

		public ApiClient _003C_003E4__this;

		public string basicAuthUsername;

		public string basicAuthPassword;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CAuthenticateCustomAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSession> _003C_003Et__builder;

		public ApiAccountCustom account;

		public bool? create;

		public string username;

		public ApiClient _003C_003E4__this;

		public string basicAuthUsername;

		public string basicAuthPassword;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CAuthenticateDeviceAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSession> _003C_003Et__builder;

		public ApiAccountDevice account;

		public bool? create;

		public string username;

		public ApiClient _003C_003E4__this;

		public string basicAuthUsername;

		public string basicAuthPassword;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CAuthenticateFacebookAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSession> _003C_003Et__builder;

		public ApiAccountFacebook account;

		public bool? create;

		public string username;

		public bool? sync;

		public ApiClient _003C_003E4__this;

		public string basicAuthUsername;

		public string basicAuthPassword;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CAuthenticateGoogleAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSession> _003C_003Et__builder;

		public ApiAccountGoogle account;

		public bool? create;

		public string username;

		public ApiClient _003C_003E4__this;

		public string basicAuthUsername;

		public string basicAuthPassword;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CDeleteNotificationsAsync_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public IEnumerable<string> ids;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CGetAccountAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiAccount> _003C_003Et__builder;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CLinkAppleAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountApple body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CLinkCustomAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountCustom body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CLinkDeviceAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountDevice body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CLinkFacebookAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountFacebook account;

		public bool? sync;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CLinkGoogleAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountGoogle body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CListChannelMessagesAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiChannelMessageList> _003C_003Et__builder;

		public string channelId;

		public int? limit;

		public bool? forward;

		public string cursor;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CListNotificationsAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiNotificationList> _003C_003Et__builder;

		public int? limit;

		public string cacheableCursor;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CListSubscriptionsAsync_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSubscriptionList> _003C_003Et__builder;

		public ApiListSubscriptionsRequest body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CReadStorageObjectsAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiStorageObjects> _003C_003Et__builder;

		public ApiReadStorageObjectsRequest body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CRpcFuncAsync_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiRpc> _003C_003Et__builder;

		public string id;

		public string payload;

		public string httpKey;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public string basicAuthUsername;

		public string basicAuthPassword;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CSessionLogoutAsync_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiSessionLogoutRequest body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CSessionRefreshAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSession> _003C_003Et__builder;

		public ApiSessionRefreshRequest body;

		public ApiClient _003C_003E4__this;

		public string basicAuthUsername;

		public string basicAuthPassword;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CUnlinkAppleAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountApple body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CUnlinkCustomAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountCustom body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CUnlinkDeviceAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountDevice body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CUnlinkFacebookAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountFacebook body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CUnlinkGoogleAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiAccountGoogle body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CUpdateAccountAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ApiUpdateAccountRequest body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CWriteStorageObjectsAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiStorageObjectAcks> _003C_003Et__builder;

		public ApiWriteStorageObjectsRequest body;

		public ApiClient _003C_003E4__this;

		public string bearerToken;

		public CancellationToken? cancellationToken;

		private TaskAwaiter<string> _003C_003Eu__1;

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

	public readonly IHttpAdapter HttpAdapter;

	private readonly Uri _baseUri;

	public int Timeout { get; set; }

	public ApiClient(Uri baseUri, IHttpAdapter httpAdapter, int timeout = 10)
	{
	}

	[AsyncStateMachine(typeof(_003CGetAccountAsync_003Ed__9))]
	public Task<IApiAccount> GetAccountAsync(string bearerToken, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUpdateAccountAsync_003Ed__10))]
	public Task UpdateAccountAsync(string bearerToken, ApiUpdateAccountRequest body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateAppleAsync_003Ed__11))]
	public Task<IApiSession> AuthenticateAppleAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountApple account, bool? create, string username, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateCustomAsync_003Ed__12))]
	public Task<IApiSession> AuthenticateCustomAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountCustom account, bool? create, string username, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateDeviceAsync_003Ed__13))]
	public Task<IApiSession> AuthenticateDeviceAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountDevice account, bool? create, string username, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateFacebookAsync_003Ed__15))]
	public Task<IApiSession> AuthenticateFacebookAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountFacebook account, bool? create, string username, bool? sync, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateGoogleAsync_003Ed__18))]
	public Task<IApiSession> AuthenticateGoogleAsync(string basicAuthUsername, string basicAuthPassword, ApiAccountGoogle account, bool? create, string username, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkAppleAsync_003Ed__20))]
	public Task LinkAppleAsync(string bearerToken, ApiAccountApple body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkCustomAsync_003Ed__21))]
	public Task LinkCustomAsync(string bearerToken, ApiAccountCustom body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkDeviceAsync_003Ed__22))]
	public Task LinkDeviceAsync(string bearerToken, ApiAccountDevice body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkFacebookAsync_003Ed__24))]
	public Task LinkFacebookAsync(string bearerToken, ApiAccountFacebook account, bool? sync, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkGoogleAsync_003Ed__27))]
	public Task LinkGoogleAsync(string bearerToken, ApiAccountGoogle body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSessionRefreshAsync_003Ed__29))]
	public Task<IApiSession> SessionRefreshAsync(string basicAuthUsername, string basicAuthPassword, ApiSessionRefreshRequest body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkAppleAsync_003Ed__30))]
	public Task UnlinkAppleAsync(string bearerToken, ApiAccountApple body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkCustomAsync_003Ed__31))]
	public Task UnlinkCustomAsync(string bearerToken, ApiAccountCustom body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkDeviceAsync_003Ed__32))]
	public Task UnlinkDeviceAsync(string bearerToken, ApiAccountDevice body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkFacebookAsync_003Ed__34))]
	public Task UnlinkFacebookAsync(string bearerToken, ApiAccountFacebook body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkGoogleAsync_003Ed__37))]
	public Task UnlinkGoogleAsync(string bearerToken, ApiAccountGoogle body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListChannelMessagesAsync_003Ed__39))]
	public Task<IApiChannelMessageList> ListChannelMessagesAsync(string bearerToken, string channelId, int? limit, bool? forward, string cursor, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListSubscriptionsAsync_003Ed__63))]
	public Task<IApiSubscriptionList> ListSubscriptionsAsync(string bearerToken, ApiListSubscriptionsRequest body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeleteNotificationsAsync_003Ed__72))]
	public Task DeleteNotificationsAsync(string bearerToken, IEnumerable<string> ids, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListNotificationsAsync_003Ed__73))]
	public Task<IApiNotificationList> ListNotificationsAsync(string bearerToken, int? limit, string cacheableCursor, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRpcFuncAsync_003Ed__75))]
	public Task<IApiRpc> RpcFuncAsync(string bearerToken, string basicAuthUsername, string basicAuthPassword, string id, string payload, string httpKey, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSessionLogoutAsync_003Ed__76))]
	public Task SessionLogoutAsync(string bearerToken, ApiSessionLogoutRequest body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReadStorageObjectsAsync_003Ed__77))]
	public Task<IApiStorageObjects> ReadStorageObjectsAsync(string bearerToken, ApiReadStorageObjectsRequest body, CancellationToken? cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWriteStorageObjectsAsync_003Ed__78))]
	public Task<IApiStorageObjectAcks> WriteStorageObjectsAsync(string bearerToken, ApiWriteStorageObjectsRequest body, CancellationToken? cancellationToken)
	{
		return null;
	}
}
