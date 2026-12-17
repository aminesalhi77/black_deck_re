using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class SayKitRemoteConfig
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetJsonFromPersistent_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public CancellationToken cancellationToken;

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
	private struct _003CGetJsonFromResources_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		private UniTask<UnityEngine.Object>.Awaiter _003C_003Eu__1;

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
	private struct _003CLoad_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> _003C_003Et__builder;

		public SayKitGameConfig config;

		public BackendType backendType;

		private int _003CupdateTime_003E5__2;

		private int _003Cvariation_003E5__3;

		private int _003CabTest_003E5__4;

		private int _003CminiGame_003E5__5;

		private string _003CsettingsJson_003E5__6;

		private string _003CnetworkJson_003E5__7;

		private string _003CmailJson_003E5__8;

		private string _003CabTagsJson_003E5__9;

		private SayKitSettingsConfig _003Csettings_003E5__10;

		private SayKitNetworkConfig _003Cnetwork_003E5__11;

		private MailConfig _003Cmail_003E5__12;

		private string[] _003CabTags_003E5__13;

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
	private struct _003CLoadLocal_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public BackendType backendType;

		private SayKitRemoteConfigType _003Ctype_003E5__2;

		private int _003CupdateTime_003E5__3;

		private int _003Cvariation_003E5__4;

		private int _003CabTest_003E5__5;

		private int _003CminiGame_003E5__6;

		private string _003CsettingsJson_003E5__7;

		private string _003CnetworkJson_003E5__8;

		private string _003CmailJson_003E5__9;

		private string _003CjsonAbTags_003E5__10;

		private SayKitSettingsConfig _003Csettings_003E5__11;

		private SayKitNetworkConfig _003Cnetwork_003E5__12;

		private MailConfig _003Cmail_003E5__13;

		private string[] _003CabTags_003E5__14;

		private UniTask<string?>.Awaiter _003C_003Eu__1;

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

	public readonly SayKitRemoteConfigType Type;

	[SerializeField]
	public int UpdateTime;

	[SerializeField]
	public int Variation;

	[SerializeField]
	private int abTest;

	[SerializeField]
	private int miniGame;

	[SerializeField]
	private string[] abTags;

	[SerializeField]
	private SayKitSettingsConfig settings;

	[SerializeField]
	private MailConfig mail;

	[SerializeField]
	private SayKitNetworkConfig network;

	private readonly string _jsonSettings;

	private readonly string _jsonMail;

	private readonly string _jsonNetwork;

	private readonly string _jsonAbTags;

	public int ABTest => 0;

	public int MiniGame => 0;

	public string[] ABTags => null;

	public SayKitSettingsConfig Settings => null;

	public MailConfig Mail => null;

	public SayKitNetworkConfig Network => null;

	private static int GetABTest(SayKitGameConfig config, BackendType backendType)
	{
		return 0;
	}

	private static int GetUpdateTime(JObject config)
	{
		return 0;
	}

	private static int GetVariation(JObject config)
	{
		return 0;
	}

	private static int GetABTest(JObject config, BackendType backendType)
	{
		return 0;
	}

	private static int GetMiniGame(SayKitGameConfig config, BackendType backendType)
	{
		return 0;
	}

	private static int GetMiniGame(JObject config, BackendType backendType)
	{
		return 0;
	}

	private static string GetSettings(SayKitGameConfig config, BackendType backendType)
	{
		return null;
	}

	private static string GetSettings(JObject config, BackendType backendType)
	{
		return null;
	}

	private static string GetMail(SayKitGameConfig config, BackendType backendType)
	{
		return null;
	}

	private static string GetMail(JObject config, BackendType backendType)
	{
		return null;
	}

	private static string GetAbTags(SayKitGameConfig config, BackendType backendType)
	{
		return null;
	}

	private static string GetAbTags(JObject config, BackendType backendType)
	{
		return null;
	}

	private static string GetNetwork(SayKitGameConfig config, BackendType backendType)
	{
		return null;
	}

	private static string GetNetwork(JObject config, BackendType backendType)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetJsonFromResources_003Ed__39))]
	private static UniTask<string> GetJsonFromResources(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetJsonFromPersistent_003Ed__40))]
	private static UniTask<string> GetJsonFromPersistent(CancellationToken cancellationToken)
	{
		return default;
	}

	private SayKitRemoteConfig(SayKitRemoteConfigType type, int updateTime, int variation, int abGroup, int miniGame, SayKitSettingsConfig settings, string jsonSettings, SayKitNetworkConfig network, string[] abTags, string jsonNetwork, MailConfig mail, string jsonMail, string jsonABTags)
	{
	}

	public static bool Compare(SayKitRemoteConfig config0, SayKitRemoteConfig config1)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CLoadLocal_003Ed__43))]
	public static UniTask<SayKitRemoteConfig> LoadLocal(BackendType backendType, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__44))]
	public static UniTask<SayKitRemoteConfig> Load(SayKitGameConfig config, BackendType backendType)
	{
		return default;
	}
}
