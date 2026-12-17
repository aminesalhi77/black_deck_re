using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BlackDeck;
using BlackDeck.UI;
using TMPro;
using UnityEngine;

public class ConfirmPurchasePopUp : BaseWindowWithData<ConfirmPurchasePopUpData>
{
	public enum Сurrency
	{
		Gem = 0,
		Coin = 2,
		None = 4
	}

	public enum ButtonColor
	{
		Green = 0,
		Blue = 2,
		Red = 4
	}

	public delegate void Message();

	[CompilerGenerated]
	private sealed class _003CSetupCoroutine_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ConfirmPurchasePopUp _003C_003E4__this;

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
		public _003CSetupCoroutine_003Ed__27(int _003C_003E1__state)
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

	[Header("Unique")]
	[SerializeField]
	private CanvasGroup canvasGroup;

	[Space]
	[SerializeField]
	private Sprite[] buttonSprites;

	[SerializeField]
	[Space]
	private TextMeshProUGUI labelText;

	[Space]
	[SerializeField]
	private RectTransform backgroundRect;

	[SerializeField]
	private RectTransform blockRect;

	[Space]
	[SerializeField]
	private GameObject rightBox;

	[Space]
	[SerializeField]
	private DownloadImage productImage;

	[SerializeField]
	private GameObject productTextData;

	[SerializeField]
	private TextMeshProUGUI productTextInfo;

	[Space]
	[SerializeField]
	private Transform buttons;

	[SerializeField]
	private GameObject button;

	private int buttonCount;

	private float saveInfoSize;

	private int textCount;

	private bool closeEverywhere;

	private const string LockTextColor = "<color=#FF2A00>{0}</color>";

	private Action _closeCallback;

	public List<Message> messages;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override bool IsDataCanBeNull => false;

	protected override void OnOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	[IteratorStateMachine(typeof(_003CSetupCoroutine_003Ed__27))]
	private IEnumerator SetupCoroutine()
	{
		return null;
	}

	public void OnButtonClick(GameObject btn)
	{
	}

	public void OnBackgroundClick()
	{
	}

	public void OnCloseButtonClick()
	{
	}

	public void SetCloseEverywhere(bool close = false)
	{
	}

	public void ResetField()
	{
	}

	public void SetButton(ButtonColor buttonColor, Сurrency сurrency, string text, Message message = null, bool isLock = false)
	{
	}

	public void SetAddText(string text)
	{
	}

	public void SetImage(string spriteName, float size = 250f)
	{
	}

	public void SetText(string label, string info, bool localize)
	{
	}

	private void SetSize()
	{
	}
}
