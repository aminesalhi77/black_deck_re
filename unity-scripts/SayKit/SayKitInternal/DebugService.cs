using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SayKitInternal.Models.DTO;
using UnityEngine;

namespace SayKitInternal;

public class DebugService
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public string requestError;

		public string versionListJson;

		public Task task;

		internal void _003CDownloadVersionList_003Eb__0(string data, string error)
		{
		}

		internal bool _003CDownloadVersionList_003Eb__1()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public bool needToUpdate;

		public Task task;

		internal void _003CCheckConfigVersion_003Eb__0(int httpStatusCode, string error)
		{
		}

		internal bool _003CCheckConfigVersion_003Eb__1()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public string requestError;

		public string backupListJson;

		public Task task;

		internal void _003CRemoteConfigInitRoutine_003Eb__0(string data, string error)
		{
		}

		internal bool _003CRemoteConfigInitRoutine_003Eb__1()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CCheckConfigVersion_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugService _003C_003E4__this;

		private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

		object IEnumerator<object>.Current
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
		public _003CCheckConfigVersion_003Ed__27(int _003C_003E1__state)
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDownloadVersionList_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugService _003C_003E4__this;

		private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

		object IEnumerator<object>.Current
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
		public _003CDownloadVersionList_003Ed__26(int _003C_003E1__state)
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CReloadRemoteConfig_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugService _003C_003E4__this;

		object IEnumerator<object>.Current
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
		public _003CReloadRemoteConfig_003Ed__25(int _003C_003E1__state)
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CRemoteConfigInitRoutine_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

		private string _003CcachePath_003E5__2;

		object IEnumerator<object>.Current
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
		public _003CRemoteConfigInitRoutine_003Ed__28(int _003C_003E1__state)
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public static string UnityExceptionContext;

	private int _lastExceptionEventTimestamp;

	public bool RewardedDisabled;

	public bool InterstitialDisabled;

	public bool BannerDisabled;

	public bool ReloadConfigEnabled;

	private Gyroscope _gyroscope;

	private long _lastGyroscopeCheckTimestampMs;

	private Quaternion _prevGyroscopeAttitude;

	private bool _gyroscopeRotateMistake;

	private int _gyroscopeRotateCount;

	public List<SayKitVersionDTO> VersionList;

	private string _selectedDebugVersion;

	private bool _manualRequestCall;

	private readonly int _requestTimeout;

	public long startInitTimeStamp;

	public readonly SayKitAdsInfoBuffer<SayKitAdInfo> SayKitAdsInfoBuffer;

	public static DebugService Instance { get; }

	public void InitDebugService()
	{
	}

	public void Update()
	{
	}

	private void UpdateGyroData()
	{
	}

	public void ChangeConfigVersion(string version)
	{
	}

	private string GetVersion()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CReloadRemoteConfig_003Ed__25))]
	public IEnumerator ReloadRemoteConfig()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDownloadVersionList_003Ed__26))]
	public IEnumerator DownloadVersionList()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CCheckConfigVersion_003Ed__27))]
	private IEnumerator CheckConfigVersion()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CRemoteConfigInitRoutine_003Ed__28))]
	private IEnumerator RemoteConfigInitRoutine()
	{
		return null;
	}

	public void LogExceptionCallback(string condition, string stackTrace, LogType type)
	{
	}

	private void LogExceptionCallbackBase(string condition, string stackTrace, LogType type, string extra = "")
	{
	}

	private string TrimExtraString(string extra)
	{
		return null;
	}

	public void AddAdInfo(string adTime, string adType, string adNetwork, string creativeId)
	{
	}
}
