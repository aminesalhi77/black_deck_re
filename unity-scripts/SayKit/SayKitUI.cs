using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class SayKitUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShowPopupOnMain_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CShowPopupOnMain_003Ed__23(int _003C_003E1__state)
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
	private sealed class _003CWaitUntilDownloadVersionList_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CWaitUntilDownloadVersionList_003Ed__33(int _003C_003E1__state)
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

	public static SayKitUI instance;

	public bool IsPopupShowed;

	private bool _debugMenuShown;

	public Sprite checkedOn;

	public Sprite checkedOff;

	public Text textTitle;

	public Text textTop;

	public Text textBottom;

	public Button buttonAccept;

	public Button buttonOk;

	public GameObject gdprPanel;

	public GameObject debugMenuPanel;

	private bool wasAccepted;

	private static Color colorAccepted;

	private static Color colorNotAccepted;

	private static string gdpr_popup_title;

	private static string gdpr_popup_text_top;

	private static string gdpr_popup_text_bottom;

	private static string gdpr_popup_button_accept;

	private static string gdpr_popup_button_ok;

	private static string gdpr_privacy_url;

	public static SayKitUI getInstance()
	{
		return null;
	}

	public static void CallShowPopup()
	{
	}

	[IteratorStateMachine(typeof(_003CShowPopupOnMain_003Ed__23))]
	private static IEnumerator ShowPopupOnMain()
	{
		return null;
	}

	private static void ShowPopup()
	{
	}

	public void ClickAccept()
	{
	}

	public void ClickOk()
	{
	}

	public void ClickTerms()
	{
	}

	private void Refresh()
	{
	}

	private void ShowPopupInternal()
	{
	}

	public void ShowSayKitUI()
	{
	}

	public void HideSayKitUI()
	{
	}

	public void ShowDebugMenu()
	{
	}

	[IteratorStateMachine(typeof(_003CWaitUntilDownloadVersionList_003Ed__33))]
	private IEnumerator WaitUntilDownloadVersionList()
	{
		return null;
	}

	public void HideDebugMenu()
	{
	}
}
