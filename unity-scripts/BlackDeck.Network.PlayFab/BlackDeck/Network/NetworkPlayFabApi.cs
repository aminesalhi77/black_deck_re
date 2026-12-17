using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using PlayFab;

namespace BlackDeck.Network;

[UsedImplicitly]
public sealed class NetworkPlayFabApi : NetworkBackendApi
{
	private class JsonNetSerializer : ISerializerPlugin, IPlayFabPlugin
	{
		public T DeserializeObject<T>(string serialized) where T : notnull
		{
			return default;
		}

		public T DeserializeObject<T>(string serialized, object serializerStrategy) where T : notnull
		{
			return default;
		}

		public object DeserializeObject(string serialized)
		{
			return null;
		}

		public string SerializeObject(object obj)
		{
			return null;
		}

		public string SerializeObject(object obj, object serializerStrategy)
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheckSession_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
	private struct _003CGetServerTime_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(DateTime time, TimeSpan cheatTimeShift, bool isRemote)> _003C_003Et__builder;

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
	private struct _003COnDestroy_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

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
	private struct _003CReLoginSession_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
	private struct _003CRefreshSession_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
	private struct _003CUpdateLoadBalancerSession_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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

	private static string SessionId => null;

	public override string Name => null;

	public override void Setup()
	{
	}

	[AsyncStateMachine(typeof(_003COnDestroy_003Ed__6))]
	public override UniTaskVoid OnDestroy(NetworkContext networkContext)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheckSession_003Ed__7))]
	public override UniTask CheckSession(NetworkContext networkContext, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshSession_003Ed__8))]
	public override UniTask RefreshSession(NetworkContext networkContext, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CReLoginSession_003Ed__9))]
	public override UniTask ReLoginSession(NetworkContext networkContext, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpdateLoadBalancerSession_003Ed__10))]
	public override UniTask UpdateLoadBalancerSession(NetworkContext networkContext, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetServerTime_003Ed__11))]
	public override UniTask<(DateTime, TimeSpan, bool)> GetServerTime(NetworkContext networkContext, CancellationToken token)
	{
		return default;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestProfileDelete(NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationPushSend(string targetUser, string pushType, bool withDelay, bool doChecks, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestLanguageChange(string language, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettingsChange(bool disableNotifications, int timeZoneShiftMinutes, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationTokenUpdate(string token, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultOfferwallGet> RequestOfferwallGet(NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultOfferwallLoot> RequestOfferwallLoot(NetworkParametersOfferwallLoot parameters, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultCdnConfig> CdnConfigGet(string[] tags, NetworkContext context)
	{
		return null;
	}

	public override void OnInitialize()
	{
	}

	public override NetworkRequestBase2<NetworkResultLogin> RequestLogin(ConfigEnums.LoginProviderType type, [NotNull] string token, bool createAccount, LoadBalancerSession? loadBalancerSession)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<TResult> CallBackend<TResult>([NotNull] string functionName, [NotNull] NetworkParametersBase parameters, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestRegisterRemoteNotification(string token, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestUpdateAvatar([NotNull] string url, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestUpdateTitleDisplayName([NotNull] string name, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestLink(ConfigEnums.LoginProviderType providerType, [NotNull] string token, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestUnlink(ConfigEnums.LoginProviderType providerType, [NotNull] string token, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultEmpty> RequestBackendLink(string id, string token, bool delete, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultAccountInfo> RequestAccountInfo(NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultInventory> RequestValidatePurchase([NotNull] IapTransaction transaction, IReadOnlyList<IDataModelItem> loot, float price, bool isSubscription, string packId, string offerId, bool isTestPurchase, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultInventory> RequestInventory(bool isAll, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultConsumeItem> RequestConsumeItem([NotNull] string item, NetworkContext context)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultConfigsGetStartup> RequestConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession? loadBalancerSession)
	{
		return null;
	}

	public override NetworkRequestBase2<NetworkResultSubscriptions> RequestSubscriptions(NetworkContext context)
	{
		return null;
	}
}
