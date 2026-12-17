using System;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ChapterUnlockWindow : AnimationBaseWindow<WindowData>
{
	private const string RootText = "PopUps.Unlock";

	private const string NextText = "PopUps.Unlock.Next";

	private const string NewChapterText = "PopUps.Unlock.NewChapter";

	private const string UnlockText = "PopUps.Unlock.Unlock";

	[Header("Unique")]
	[SerializeField]
	[Space]
	private CanvasGroup mainCanvasGroup;

	[SerializeField]
	private CanvasGroup shadowCanvasGroup;

	[SerializeField]
	private CanvasGroup iconFXCanvasGroup;

	[SerializeField]
	private CanvasGroup iconCanvasGroup;

	[SerializeField]
	private CanvasGroup lineFXCanvasGroup;

	[SerializeField]
	private CanvasGroup lineCanvasGroup;

	[SerializeField]
	private CanvasGroup buttonCanvasGroup;

	[SerializeField]
	[Space]
	private TextMeshProUGUI newChapterText;

	[SerializeField]
	private TextMeshProUGUI unlockedText;

	[Space]
	[SerializeField]
	private RectTransform button;

	[SerializeField]
	private TextMeshProUGUI buttonText;

	private bool _isClose;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public Action ButtonAction { get; set; }

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnButtonClick()
	{
	}

	protected override void PlayAnimation()
	{
	}

	private void Action1()
	{
	}

	private void Action2()
	{
	}

	private void Action3()
	{
	}

	public void Close()
	{
	}

	private void CloseAction()
	{
	}
}
