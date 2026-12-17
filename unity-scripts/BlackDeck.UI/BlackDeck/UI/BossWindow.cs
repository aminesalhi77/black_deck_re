using UnityEngine;

namespace BlackDeck.UI;

public class BossWindow : AnimationBaseWindow<WindowData>
{
	[Header("Unique")]
	[SerializeField]
	private CanvasGroup mainCanvasGroup;

	[SerializeField]
	private CanvasGroup lightCanvasGroup;

	[SerializeField]
	private CanvasGroup iconCanvasGroup;

	[SerializeField]
	private CanvasGroup textCanvasGroup;

	private bool _isClose;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void ResetWindow()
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
}
