using System;
using BlackDeck;
using BlackDeck.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class ErrorPanel : BaseWindowWithData<ErrorPanelWindowData>
{
	[SerializeField]
	private CanvasGroup errorPanel;

	[SerializeField]
	private RectTransform errorPanelRect;

	[SerializeField]
	private TextMeshProUGUI errorPanelText;

	private Action _closeErrorAction;

	private Tween _fadeErrorTween;

	private bool _isErrorPanelClosed;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	public override void OnBack()
	{
	}

	public void OnButtonClick()
	{
	}
}
