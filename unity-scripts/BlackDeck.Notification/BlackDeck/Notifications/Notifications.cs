using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Notifications;

public class Notifications : INotification, IModule
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitDownloadConfigs_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public Notifications _003C_003E4__this;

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

	private readonly NotificationService _notificationService;

	private IFeatureApplication _featureApplication;

	private IFeatureTutorial _featureTutorial;

	private IFeatureTimer _featureTimer;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureArena _featureArena;

	private IFeatureGemMine _featureGemMine;

	private IFeatureGuilds _featureGuilds;

	private IFeatureSparringPit _featureSparringPit;

	private IFeaturePlayer _featurePlayer;

	private IFeatureSubscribe _featureSubscribe;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureRemoteNotifications _featureRemoteNotifications;

	private IFeatureResources _featureResources;

	private IFeatureRank _featureRank;

	private IConfigNotifications _configNotifications;

	public bool IsReady { get; private set; }

	public int Order => 0;

	private void Setup()
	{
	}

	[AsyncStateMachine(typeof(_003CWaitDownloadConfigs_003Ed__22))]
	private UniTaskVoid WaitDownloadConfigs(CancellationToken token)
	{
		return default;
	}

	public void DisableNotifications()
	{
	}

	public void EnableNotifications()
	{
	}

	public void OnApplicationResume()
	{
	}

	public void OnApplicationPause()
	{
	}

	private void RegistrationChannel(string localizeKey)
	{
	}

	private bool IsNight(ref DateTime time)
	{
		return false;
	}

	private void RegistrationNotifications()
	{
	}

	private bool IsAvailableNotification(IConfigNotification configNotification, ref DateTime time, ref DateTime targetTime, out string notificationSuffix)
	{
		notificationSuffix = null;
		return false;
	}

	private bool IsAvailableTimerNotification(IConfigNotification configNotification, ref DateTime time, out DateTime targetTime)
	{
		targetTime = default;
		return false;
	}

	private void RegistrationNotification(IReadOnlyList<IConfigNotification> notifications, ref DateTime time, ref DateTime targetTime)
	{
	}

	private void RegistrationTimerNotification(IConfigNotification configNotification)
	{
	}

	private void RegistrationNotification(ref DateTime targetTime, string localizeKey, ConfigEnums.NotificationType type, string notificationSuffix = "")
	{
	}

	private static DateTime GetLocalDeviceTime(DateTime gameTime)
	{
		return default;
	}
}
