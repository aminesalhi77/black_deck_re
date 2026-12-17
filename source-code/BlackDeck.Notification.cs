using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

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
public class NotificationExtensionManagerBridge
{
	public static void TryRegisterNotifications(bool ignoreBeforeIOS12)
	{
		throw null;
	}

	public static int GetLastNotificationActionIndex()
	{
		throw null;
	}

	public static void TryCreateLocalNoticationWithParams(string stringTitle, string stringBody, string stringID, int seconds, string textID, string key1 = "", string val1 = "", string key2 = "", string val2 = "")
	{
		throw null;
	}

	public static void ClearLocalNotifications()
	{
		throw null;
	}

	public static void ResetActionIndex()
	{
		throw null;
	}

	public static string GetAuthorizationStatus()
	{
		throw null;
	}

	public static void GetNotificationsSettings(ref int sound, ref int badges, ref int center, ref int lockScreen, ref int banners)
	{
		throw null;
	}

	private static bool IsPosSet(int s, int pos)
	{
		throw null;
	}

	public static int GetTextID()
	{
		throw null;
	}

	public static int GetTriggerTime()
	{
		throw null;
	}

	public NotificationExtensionManagerBridge()
	{
		throw null;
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
namespace BlackDeck.Notifications
{
	public class AndroidService : NotificationService
	{
		public AndroidService()
		{
			throw null;
		}

		public override void CancelAll()
		{
			throw null;
		}

		public override void Registration(string title, string body, string channel, DateTime time, ConfigEnums.NotificationType type)
		{
			throw null;
		}

		public override void RegisterChannels(string id, string name, object importance, string description)
		{
			throw null;
		}

		public override void CheckOpenNotification()
		{
			throw null;
		}
	}
	public abstract class NotificationService
	{
		public static readonly ILogger Logger;

		public virtual void CancelAll()
		{
			throw null;
		}

		public virtual void Registration(string title, string body, string channel, DateTime time, ConfigEnums.NotificationType type)
		{
			throw null;
		}

		public virtual void RegisterChannels(string id, string name, object importance, string description)
		{
			throw null;
		}

		public virtual void CheckOpenNotification()
		{
			throw null;
		}

		protected string CreatePushNotificationJsonData(ConfigEnums.NotificationType type, DateTime time)
		{
			throw null;
		}

		protected NotificationService()
		{
			throw null;
		}

		static NotificationService()
		{
			throw null;
		}
	}
	public class EmptyService : NotificationService
	{
		public EmptyService()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NotificationBehavior : MonoBehaviour
	{
		private bool _isPaused;

		private void OnApplicationPause(bool pauseStatus)
		{
			throw null;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			throw null;
		}

		public NotificationBehavior()
		{
			throw null;
		}
	}
	public class Notifications : INotification, IModule
	{
		[StructLayout((LayoutKind)3)]
		private struct <WaitDownloadConfigs>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskVoidMethodBuilder <>t__builder;

			public CancellationToken token;

			public Notifications <>4__this;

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

		public bool IsReady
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

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public Notifications()
		{
			throw null;
		}

		private void Setup()
		{
			throw null;
		}

		private UniTaskVoid WaitDownloadConfigs(CancellationToken token)
		{
			throw null;
		}

		public void DisableNotifications()
		{
			throw null;
		}

		public void EnableNotifications()
		{
			throw null;
		}

		public void OnApplicationResume()
		{
			throw null;
		}

		public void OnApplicationPause()
		{
			throw null;
		}

		private void RegistrationChannel(string localizeKey)
		{
			throw null;
		}

		private bool IsNight(ref DateTime time)
		{
			throw null;
		}

		private void RegistrationNotifications()
		{
			throw null;
		}

		private bool IsAvailableNotification(IConfigNotification configNotification, ref DateTime time, ref DateTime targetTime, out string notificationSuffix)
		{
			throw null;
		}

		private bool IsAvailableTimerNotification(IConfigNotification configNotification, ref DateTime time, out DateTime targetTime)
		{
			throw null;
		}

		private void RegistrationNotification(IReadOnlyList<IConfigNotification> notifications, ref DateTime time, ref DateTime targetTime)
		{
			throw null;
		}

		private void RegistrationTimerNotification(IConfigNotification configNotification)
		{
			throw null;
		}

		private void RegistrationNotification(ref DateTime targetTime, string localizeKey, ConfigEnums.NotificationType type, string notificationSuffix = "")
		{
			throw null;
		}

		private static DateTime GetLocalDeviceTime(DateTime gameTime)
		{
			throw null;
		}
	}
	public static class NotificationsConst
	{
		public const string PrefixKey = "Notifications.";

		public const string SuffixChannelID = ".Channel.ID";

		public const string SuffixChannelName = ".Channel.Name";

		public const string SuffixChannelDescription = ".Channel.Desc";

		public const string SuffixTitle = ".Title";

		public const string SuffixBody = ".Body";

		public const string ID = "id";

		public const string FireTime = "fire_time";

		public const string Type = "type";

		public const string Local = "local";
	}
}
