using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using SayKitInternal;
using UnityEngine;
using UnityEngine.Video;

public class SayPromo : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public string responseData;

		public string requestError;

		internal void _003CInitRoutine_003Eb__0(string data, string error)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public bool downloadingError;

		public byte[] downloadingData;

		public Action<byte[], string> _003C_003E9__0;

		internal void _003CDownloadCrossPromoCreatives_003Eb__0(byte[] data, string error)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CClickRoutine_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string clickUrl;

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
		public _003CClickRoutine_003Ed__21(int _003C_003E1__state)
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
	private sealed class _003CDownloadCrossPromoCreatives_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private SayPromoResponseLine[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private SayPromoResponseLine _003Cline_003E5__4;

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
		public _003CDownloadCrossPromoCreatives_003Ed__15(int _003C_003E1__state)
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
	private sealed class _003CGetCrossPromoData_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action<string, string> onCompleted;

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
		public _003CGetCrossPromoData_003Ed__11(int _003C_003E1__state)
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
	private sealed class _003CInitRoutine_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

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
		public _003CInitRoutine_003Ed__10(int _003C_003E1__state)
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
	private sealed class _003CProcessingCrossPromoResponse_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string responseData;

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
		public _003CProcessingCrossPromoResponse_003Ed__12(int _003C_003E1__state)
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
	private sealed class _003CTrackImpression_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CTrackImpression_003Ed__19(int _003C_003E1__state)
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

	private static SayPromo _instance;

	private static bool _wasInitialized;

	private static bool _isClickProcessing;

	private static string _skadData;

	private static int _currentLine;

	private static SayPromoResponseLine[] _lines;

	private static bool _isInitialized;

	private static List<string> _cachedExternalIds;

	public static void Init()
	{
	}

	private static string GetUrl()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CInitRoutine_003Ed__10))]
	private static IEnumerator InitRoutine()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetCrossPromoData_003Ed__11))]
	private static IEnumerator GetCrossPromoData(Action<string, string> onCompleted)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CProcessingCrossPromoResponse_003Ed__12))]
	private static IEnumerator ProcessingCrossPromoResponse(string responseData)
	{
		return null;
	}

	private static void UpdateCachedCreatives()
	{
	}

	private static void CheckAppInstalledAndCachedCreatives()
	{
	}

	[IteratorStateMachine(typeof(_003CDownloadCrossPromoCreatives_003Ed__15))]
	private static IEnumerator DownloadCrossPromoCreatives()
	{
		return null;
	}

	private static bool IsAvailable()
	{
		return false;
	}

	private static void NextLine()
	{
	}

	public static void Show(VideoPlayer videoPlayer)
	{
	}

	[IteratorStateMachine(typeof(_003CTrackImpression_003Ed__19))]
	private static IEnumerator TrackImpression()
	{
		return null;
	}

	public static void Click()
	{
	}

	[IteratorStateMachine(typeof(_003CClickRoutine_003Ed__21))]
	private static IEnumerator ClickRoutine(string clickUrl)
	{
		return null;
	}

	private static string GenerateClickId()
	{
		return null;
	}

	private static void RemoveCachedCreatives(bool checkPreviousSaving, string externalId = "")
	{
	}

	private static string GetCachedExternalIds()
	{
		return null;
	}

	private static void HandleError(string errorMessage, string extra = "")
	{
	}
}
