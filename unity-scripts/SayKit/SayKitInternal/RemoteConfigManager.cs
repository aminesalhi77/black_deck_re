using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SayKitInternal;

internal class RemoteConfigManager
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public string networkError;

		public string backupListJson;

		public Task task;

		internal void _003CDownloadConfigV3_003Eb__0(string data, string error)
		{
		}

		internal bool _003CDownloadConfigV3_003Eb__1()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CDownloadConfigV3_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RemoteConfigManager _003C_003E4__this;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private long _003CstartTimestamp_003E5__2;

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
		public _003CDownloadConfigV3_003Ed__10(int _003C_003E1__state)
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
	private sealed class _003CRequestRemoteConfigUpdate_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RemoteConfigManager _003C_003E4__this;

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
		public _003CRequestRemoteConfigUpdate_003Ed__9(int _003C_003E1__state)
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

	public bool Initialized;

	private bool _shouldInitLocal;

	public RemoteConfig Config;

	public static RemoteConfigManager Instance { get; }

	private string GetUrl()
	{
		return null;
	}

	private static string GetCachePath()
	{
		return null;
	}

	public void InitializeLocalConfig(string appKey, string version)
	{
	}

	[IteratorStateMachine(typeof(_003CRequestRemoteConfigUpdate_003Ed__9))]
	public IEnumerator RequestRemoteConfigUpdate()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDownloadConfigV3_003Ed__10))]
	private IEnumerator DownloadConfigV3()
	{
		return null;
	}

	public void ConfigInitialized(string data)
	{
	}
}
