using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BlackDeck;
using BlackDeck.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WarningPopUp : BaseWindowWithData<WarningPopUpControllerWindowData>, ISubWindow
{
	public enum ButtonColor
	{
		Red = 0,
		Blue = 2,
		Green = 4,
		Violet = 6
	}

	public enum WarningSprite
	{
		Default = 0,
		FLashOffer = 1,
		Update = 2,
		Wait = 3
	}

	public enum PopUpType
	{
		None = 0,
		AlreadyInGuild = 1
	}

	public delegate void Message();

	[CompilerGenerated]
	private sealed class _003CSetupCoroutine_003Ed__61 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WarningPopUp _003C_003E4__this;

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
		public _003CSetupCoroutine_003Ed__61(int _003C_003E1__state)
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

	public static WarningPopUp instance;

	[Header("Unique")]
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	[Space]
	private Sprite[] buttonSprites;

	[Space]
	[SerializeField]
	private TMP_Text labelText;

	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	[Space]
	private RectTransform infoRect;

	[Space]
	[SerializeField]
	private ContentSizeFitter infoSizeFitter;

	[SerializeField]
	[Space]
	private Transform buttons;

	[SerializeField]
	[Space]
	private Transform space;

	[Space]
	[SerializeField]
	private Transform line;

	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private GameObject closeState;

	[SerializeField]
	private GameObject dontShowState;

	[SerializeField]
	private GameObject dontShowCheckState;

	[Space]
	[SerializeField]
	private GameObject itemsState;

	[SerializeField]
	private EffectScroll itemsScroll;

	[SerializeField]
	private Transform itemsRoot;

	[SerializeField]
	[Header("Warning Icon Panel")]
	private Sprite[] warningSprites;

	[SerializeField]
	private Image warningImage;

	[SerializeField]
	private GameObject warningIconPanelState;

	[Header("Resource Panel")]
	[SerializeField]
	private GameObject resourcePanel;

	[SerializeField]
	private DownloadImage resourceImage;

	[SerializeField]
	private TMP_Text resourceText;

	private readonly List<LootItem> _items;

	private float saveInfoSize;

	private PopUpType popUpType;

	private bool closeEverywhere;

	private bool _isNeedHide;

	private int _offset;

	private Func<bool> _dontShowGetValue;

	private Action<bool> _dontShowSetValue;

	public List<Message> messages;

	public Action OnClosed;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public string IdentityTag { get; set; }

	public PopUpType WarningPopUpType => PopUpType.None;

	public static bool IsShowWarningIcon
	{
		set
		{
		}
	}

	public bool IsWarningIcon
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool CloseEverywhere
	{
		set
		{
		}
	}

	public override bool IsDataCanBeNull => false;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void AfterClose()
	{
	}

	public override void SetOrderCanvases(int order)
	{
	}

	private void SetupItems(IReadOnlyList<IDataModelItem> items)
	{
	}

	public static void SetItems(IReadOnlyList<IDataModelItem> items)
	{
	}

	[IteratorStateMachine(typeof(_003CSetupCoroutine_003Ed__61))]
	private IEnumerator SetupCoroutine()
	{
		return null;
	}

	private void OnButtonClick(GameObject btn)
	{
	}

	public override void OnBack()
	{
	}

	public void CloseButtonOnClick()
	{
	}

	public void OnCloseButtonClick()
	{
	}

	public DefaultButton SetButtonColor(ButtonColor buttonColor, string text, bool localize, Message message = null)
	{
		return null;
	}

	public void SetTextMessage(string label, string info, bool localize)
	{
	}

	public static void SetupResourcePanel(int resourceAmount, string resourceImg)
	{
	}

	public void SetWarningImageSprite(WarningSprite warningSprite)
	{
	}

	public void SetWarningPopUpType(PopUpType popUpType)
	{
	}

	public static void SetCloseEverywhere(bool close = true)
	{
	}

	public static void SetCloseAction(Action onClose)
	{
	}

	public static void SetButton(ButtonColor buttonColor, string text, bool localize, Message message = null)
	{
	}

	public static void SetText(string label, string info, bool localize)
	{
	}

	public static void SetWarningSprite(WarningSprite warningSprite)
	{
	}

	public static void SetPopUpType(PopUpType popUpType)
	{
	}

	public void SetDontShowState(bool isDontState, Func<bool> getValue = null, Action<bool> setValue = null)
	{
	}

	public void OnDontShowTap()
	{
	}

	private void UpdateDontShowValue()
	{
	}

	private void SetSize()
	{
	}
}
