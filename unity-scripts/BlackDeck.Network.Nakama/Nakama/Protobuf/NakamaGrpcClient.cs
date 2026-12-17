using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using BlackDeck;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace Nakama.Protobuf;

internal class NakamaGrpcClient : IClient
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAddFriendsAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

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
	private struct _003CAuthenticateAppleAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public string token;

		public string username;

		public bool create;

		public Dictionary<string, string> vars;

		public NakamaGrpcClient _003C_003E4__this;

		public CancellationToken canceller;

		private AuthenticateAppleRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private TaskAwaiter<Session> _003C_003Eu__1;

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
	private struct _003CAuthenticateCustomAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public string id;

		public string username;

		public bool create;

		public Dictionary<string, string> vars;

		public NakamaGrpcClient _003C_003E4__this;

		public CancellationToken canceller;

		private AuthenticateCustomRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private TaskAwaiter<Session> _003C_003Eu__1;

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
	private struct _003CAuthenticateDeviceAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public string id;

		public string username;

		public bool create;

		public Dictionary<string, string> vars;

		public NakamaGrpcClient _003C_003E4__this;

		public CancellationToken canceller;

		private AuthenticateDeviceRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private TaskAwaiter<Session> _003C_003Eu__1;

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
	private struct _003CAuthenticateEmailAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public string email;

		public string password;

		public string username;

		public bool create;

		public Dictionary<string, string> vars;

		public NakamaGrpcClient _003C_003E4__this;

		public CancellationToken canceller;

		private AuthenticateEmailRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private TaskAwaiter<Session> _003C_003Eu__1;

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
	private struct _003CAuthenticateFacebookAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public string token;

		public string username;

		public bool create;

		public Dictionary<string, string> vars;

		public NakamaGrpcClient _003C_003E4__this;

		public CancellationToken canceller;

		private AuthenticateFacebookRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private TaskAwaiter<Session> _003C_003Eu__1;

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
	private struct _003CAuthenticateGameCenterAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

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
	private struct _003CAuthenticateGoogleAsync_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public string token;

		public string username;

		public bool create;

		public NakamaGrpcClient _003C_003E4__this;

		public CancellationToken canceller;

		private AuthenticateGoogleRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private TaskAwaiter<Session> _003C_003Eu__1;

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
	private struct _003CDeleteNotificationsAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public IEnumerable<string> ids;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private DeleteNotificationsRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CDeleteStorageObjectsAsync_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public StorageObjectId[] ids;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private DeleteStorageObjectsRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CGetAccountAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiAccount> _003C_003Et__builder;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private Empty _003Crequest_003E5__2;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Account> _003C_003Eu__2;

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
	private struct _003CGetRequestCallOptions_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CallOptions> _003C_003Et__builder;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private UniTask<Metadata>.Awaiter _003C_003Eu__1;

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
	private struct _003CGetRequestMetadata_003Ed__131 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Metadata> _003C_003Et__builder;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private TaskAwaiter<ISession> _003C_003Eu__1;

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
	private struct _003CLinkAppleAsync_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string token;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountApple _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CLinkCustomAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string id;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountCustom _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CLinkDeviceAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string id;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountDevice _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CLinkFacebookAsync_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string token;

		public bool? import;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private LinkFacebookRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CLinkGoogleAsync_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string token;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountGoogle _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CListChannelMessagesAsync_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiChannelMessageList> _003C_003Et__builder;

		public string channelId;

		public int limit;

		public bool forward;

		public string cursor;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private ListChannelMessagesRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<ChannelMessageList> _003C_003Eu__2;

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
	private struct _003CListNotificationsAsync_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiNotificationList> _003C_003Et__builder;

		public int limit;

		public string cacheableCursor;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private ListNotificationsRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<NotificationList> _003C_003Eu__2;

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
	private struct _003CListSubscriptionsAsync_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiSubscriptionList> _003C_003Et__builder;

		public int limit;

		public string cursor;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private ListSubscriptionsRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<SubscriptionList> _003C_003Eu__2;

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
	private struct _003CReadStorageObjectsAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiStorageObjects> _003C_003Et__builder;

		public IApiReadStorageObjectId[] ids;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private ReadStorageObjectsRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<StorageObjects> _003C_003Eu__2;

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
	private struct _003CRpcAsync_003Ed__104 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiRpc> _003C_003Et__builder;

		public string id;

		public string payload;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private Rpc _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Rpc> _003C_003Eu__2;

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
	private struct _003CSessionLogoutAsync_003Ed__108 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ISession session;

		public NakamaGrpcClient _003C_003E4__this;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private SessionLogoutRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CSessionRefreshAsync_003Ed__110 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISession> _003C_003Et__builder;

		public ISession session;

		public Dictionary<string, string> vars;

		public NakamaGrpcClient _003C_003E4__this;

		public CancellationToken canceller;

		private TaskAwaiter<Session> _003C_003Eu__1;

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
	private struct _003CUnlinkAppleAsync_003Ed__111 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string token;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountApple _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CUnlinkCustomAsync_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string id;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountCustom _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CUnlinkDeviceAsync_003Ed__113 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string id;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountDevice _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CUnlinkEmailAsync_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string email;

		public string password;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountEmail _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CUnlinkFacebookAsync_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string token;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountFacebook _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CUnlinkGoogleAsync_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string token;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private AccountGoogle _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CUpdateAccountAsync_003Ed__119 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string username;

		public string displayName;

		public string avatarUrl;

		public string langTag;

		public string location;

		public string timezone;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private UpdateAccountRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<Empty> _003C_003Eu__2;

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
	private struct _003CWriteStorageObjectsAsync_003Ed__128 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IApiStorageObjectAcks> _003C_003Et__builder;

		public IApiWriteStorageObject[] objects;

		public NakamaGrpcClient _003C_003E4__this;

		public ISession session;

		public RetryConfiguration retryConfiguration;

		public CancellationToken canceller;

		private WriteStorageObjectsRequest _003Crequest_003E5__2;

		private DateTime _003CstartTime_003E5__3;

		private StatusCode _003CstatusCode_003E5__4;

		private UniTask<CallOptions>.Awaiter _003C_003Eu__1;

		private TaskAwaiter<StorageObjectAcks> _003C_003Eu__2;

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

	private const string SCHEME = "grpc";

	private readonly Nakama.NakamaClient _client;

	private readonly Nakama.NakamaClient _clientWithRetryPolicy;

	[CompilerGenerated]
	private Action<ISession>? m_ReceivedSessionUpdated;

	private IReadOnlyList<string> _excludedRetryRpcRequests;

	public bool AutoRefreshSession { get; }

	public RetryConfiguration GlobalRetryConfiguration { get; set; }

	public string Host { get; }

	public int Port { get; }

	public string Scheme { get; }

	public string ServerKey { get; }

	public int Timeout { get; set; }

	public ILogger Logger { get; set; }

	public LoadBalancerSession? LoadBalancerSession { get; }

	public INetworkTimeTracker? TimeTracker { get; set; }

	public string LoginToken { get; }

	public event Action<ISession>? ReceivedSessionUpdated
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

	public NakamaGrpcClient(SayKitNetworkConfig settings, LoadBalancerSession? loadBalancerSession, string loginToken, bool autoRefreshSession = true)
	{
	}

	[AsyncStateMachine(typeof(_003CAddFriendsAsync_003Ed__45))]
	public Task AddFriendsAsync(ISession session, IEnumerable<string> ids, IEnumerable<string> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task AddGroupUsersAsync(ISession session, string groupId, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateAppleAsync_003Ed__47))]
	public Task<ISession> AuthenticateAppleAsync(string token, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateCustomAsync_003Ed__48))]
	public Task<ISession> AuthenticateCustomAsync(string id, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateDeviceAsync_003Ed__49))]
	public Task<ISession> AuthenticateDeviceAsync(string id, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateEmailAsync_003Ed__50))]
	public Task<ISession> AuthenticateEmailAsync(string email, string password, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateFacebookAsync_003Ed__51))]
	public Task<ISession> AuthenticateFacebookAsync(string token, string username = null, bool create = true, bool import = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateGameCenterAsync_003Ed__52))]
	public Task<ISession> AuthenticateGameCenterAsync(string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAuthenticateGoogleAsync_003Ed__53))]
	public Task<ISession> AuthenticateGoogleAsync(string token, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<ISession> AuthenticateSteamAsync(string token, string username = null, bool create = true, bool import = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task BanGroupUsersAsync(ISession session, string groupId, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task BlockFriendsAsync(ISession session, IEnumerable<string> ids, IEnumerable<string> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiGroup> CreateGroupAsync(ISession session, string name, string description = "", string avatarUrl = null, string langTag = null, bool open = true, int maxCount = 100, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task DeleteAccountAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task DeleteFriendsAsync(ISession session, IEnumerable<string> ids, IEnumerable<string> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task DeleteGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task DeleteLeaderboardRecordAsync(ISession session, string leaderboardId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeleteNotificationsAsync_003Ed__62))]
	public Task DeleteNotificationsAsync(ISession session, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeleteStorageObjectsAsync_003Ed__63))]
	public Task DeleteStorageObjectsAsync(ISession session, StorageObjectId[] ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task DeleteTournamentRecordAsync(ISession session, string tournamentId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task DemoteGroupUsersAsync(ISession session, string groupId, IEnumerable<string> userIds, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task EventAsync(ISession session, string name, Dictionary<string, string> properties, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetAccountAsync_003Ed__67))]
	public Task<IApiAccount> GetAccountAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiValidatedSubscription> GetSubscriptionAsync(ISession session, string productId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiUsers> GetUsersAsync(ISession session, IEnumerable<string> ids, IEnumerable<string> usernames = null, IEnumerable<string> facebookIds = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task ImportFacebookFriendsAsync(ISession session, string token, bool? reset = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task ImportSteamFriendsAsync(ISession session, string token, bool? reset = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task JoinGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task JoinTournamentAsync(ISession session, string tournamentId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task KickGroupUsersAsync(ISession session, string groupId, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task LeaveGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkAppleAsync_003Ed__76))]
	public Task LinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkCustomAsync_003Ed__77))]
	public Task LinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkDeviceAsync_003Ed__78))]
	public Task LinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task LinkEmailAsync(ISession session, string email, string password, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkFacebookAsync_003Ed__80))]
	public Task LinkFacebookAsync(ISession session, string token, bool? import, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task LinkGameCenterAsync(ISession session, string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLinkGoogleAsync_003Ed__82))]
	public Task LinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task LinkSteamAsync(ISession session, string token, bool import, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiChannelMessageList> ListChannelMessagesAsync(ISession session, IChannel channel, int limit = 1, bool forward = true, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListChannelMessagesAsync_003Ed__85))]
	public Task<IApiChannelMessageList> ListChannelMessagesAsync(ISession session, string channelId, int limit = 1, bool forward = true, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiFriendList> ListFriendsAsync(ISession session, int? state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiGroupUserList> ListGroupUsersAsync(ISession session, string groupId, int? state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiGroupList> ListGroupsAsync(ISession session, string name = null, int limit = 1, string cursor = null, string langTag = null, int? members = null, bool? open = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiLeaderboardRecordList> ListLeaderboardRecordsAsync(ISession session, string leaderboardId, IEnumerable<string> ownerIds = null, long? expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiLeaderboardRecordList> ListLeaderboardRecordsAroundOwnerAsync(ISession session, string leaderboardId, string ownerId, long? expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiMatchList> ListMatchesAsync(ISession session, int min, int max, int limit, bool authoritative, string label, string query, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListNotificationsAsync_003Ed__92))]
	public Task<IApiNotificationList> ListNotificationsAsync(ISession session, int limit = 1, string cacheableCursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiStorageObjectList> ListStorageObjects(ISession session, string collection, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiStorageObjectList> ListStorageObjectsAsync(ISession session, string collection, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CListSubscriptionsAsync_003Ed__95))]
	public Task<IApiSubscriptionList> ListSubscriptionsAsync(ISession session, int limit, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiTournamentRecordList> ListTournamentRecordsAroundOwnerAsync(ISession session, string tournamentId, string ownerId, long? expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiTournamentRecordList> ListTournamentRecordsAsync(ISession session, string tournamentId, IEnumerable<string> ownerIds = null, long? expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiTournamentList> ListTournamentsAsync(ISession session, int categoryStart, int categoryEnd, int? startTime = null, int? endTime = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiUserGroupList> ListUserGroupsAsync(ISession session, int? state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiUserGroupList> ListUserGroupsAsync(ISession session, string userId, int? state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiStorageObjectList> ListUsersStorageObjectsAsync(ISession session, string collection, string userId, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task PromoteGroupUsersAsync(ISession session, string groupId, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReadStorageObjectsAsync_003Ed__103))]
	public Task<IApiStorageObjects> ReadStorageObjectsAsync(ISession session, IApiReadStorageObjectId[] ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRpcAsync_003Ed__104))]
	public Task<IApiRpc> RpcAsync(ISession session, string id, string payload, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiRpc> RpcAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiRpc> RpcAsync(string httpKey, string id, string payload, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiRpc> RpcAsync(string httpKey, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSessionLogoutAsync_003Ed__108))]
	public Task SessionLogoutAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task SessionLogoutAsync(string authToken, string refreshToken, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSessionRefreshAsync_003Ed__110))]
	public Task<ISession> SessionRefreshAsync(ISession session, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkAppleAsync_003Ed__111))]
	public Task UnlinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkCustomAsync_003Ed__112))]
	public Task UnlinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkDeviceAsync_003Ed__113))]
	public Task UnlinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkEmailAsync_003Ed__114))]
	public Task UnlinkEmailAsync(ISession session, string email, string password, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkFacebookAsync_003Ed__115))]
	public Task UnlinkFacebookAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task UnlinkGameCenterAsync(ISession session, string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUnlinkGoogleAsync_003Ed__117))]
	public Task UnlinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task UnlinkSteamAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUpdateAccountAsync_003Ed__119))]
	public Task UpdateAccountAsync(ISession session, string username, string displayName = null, string avatarUrl = null, string langTag = null, string location = null, string timezone = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task UpdateGroupAsync(ISession session, string groupId, string name, bool open, string description = null, string avatarUrl = null, string langTag = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiValidatePurchaseResponse> ValidatePurchaseAppleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiValidatePurchaseResponse> ValidatePurchaseFacebookInstantAsync(ISession session, string signedRequest, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiValidatePurchaseResponse> ValidatePurchaseGoogleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiValidatePurchaseResponse> ValidatePurchaseHuaweiAsync(ISession session, string receipt, string signature, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiValidateSubscriptionResponse> ValidateSubscriptionAppleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiValidateSubscriptionResponse> ValidateSubscriptionGoogleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiLeaderboardRecord> WriteLeaderboardRecordAsync(ISession session, string leaderboardId, long score, long subScore = 0L, string metadata = null, ApiOperator apiOperator = ApiOperator.NO_OVERRIDE, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWriteStorageObjectsAsync_003Ed__128))]
	public Task<IApiStorageObjectAcks> WriteStorageObjectsAsync(ISession session, IApiWriteStorageObject[] objects, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	public Task<IApiLeaderboardRecord> WriteTournamentRecordAsync(ISession session, string tournamentId, long score, long subScore = 0L, string metadata = null, ApiOperator apiOperator = ApiOperator.NO_OVERRIDE, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
	{
		return null;
	}

	private Metadata GetAuthMetadata()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetRequestMetadata_003Ed__131))]
	private UniTask<Metadata> GetRequestMetadata(ISession session, RetryConfiguration retryConfiguration, CancellationToken canceller)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetRequestCallOptions_003Ed__132))]
	private UniTask<CallOptions> GetRequestCallOptions(ISession session, RetryConfiguration retryConfiguration, CancellationToken canceller)
	{
		return default;
	}

	private string GetStatus(StatusCode statusCode)
	{
		return null;
	}

	private ApiResponseException ToApiResponseException(RpcException e)
	{
		return null;
	}

	private long GetHttpStatusCode(StatusCode statusCode)
	{
		return 0L;
	}
}
