using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public sealed class Log : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLoopSaveLogs_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		private List<string>.Enumerator _003C_003E7__wrap1;

		private TaskAwaiter _003C_003Eu__1;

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

	public static readonly ILogger? DefaultLogger;

	public const string CATEGORY_DATA = "Data";

	public const string CATEGORY_CONFIG = "Config";

	public const string CATEGORY_NETWORK = "Network";

	public const string CATEGORY_HTTP = "Http";

	public const string CATEGORY_UI = "UI";

	public const string CATEGORY_APP = "App";

	public const string CATEGORY_IAP = "IAP";

	public const string CATEGORY_ADS = "Ads";

	public const string CATEGORY_ANALYTICS = "Analytics";

	public const string CATEGORY_NOTIFICATIONS = "Notifications";

	public const string CATEGORY_PERFORMANCE = "Perf";

	public const string CATEGORY_EVENTS = "Events";

	public const string CATEGORY_CREATE_MANAGER = "CreateManager";

	public const string CATEGORY_TUTORIAL = "Tutorial";

	public const string CATEGORY_SUPPORT = "Support";

	public const string CATEGORY_FEATURE = "Feature";

	public const string CATEGORY_LOCALIZATION = "Localization";

	private static readonly string LogsPath;

	private static string? _filePath;

	private static FileStream? _fileStream;

	private static StreamWriter? _streamWriter;

	private static CancellationTokenSource? _cancellationTokenSource;

	private static readonly List<string> Lines;

	private static readonly List<string> LinesForSave;

	public static void Write(string line)
	{
	}

	static Log()
	{
	}

	public static void Cancel()
	{
	}

	public static void Initialize()
	{
	}

	[AsyncStateMachine(typeof(_003CLoopSaveLogs_003Ed__29))]
	private static Task LoopSaveLogs(CancellationToken cancellationToken)
	{
		return null;
	}

	public static void LogsClear()
	{
	}

	public static void LogsShare()
	{
	}

	public static ILogger? GetLogger()
	{
		return null;
	}

	public static ILogger GetLogger(string categoryName, string typeName)
	{
		return null;
	}

	public static ILogger? GetLogger<T>(string categoryName)
	{
		return null;
	}
}
