using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class AnimationTopBarBaseWindow<T> : BaseWindowWithData<T>, ITopPanelWindow where T : notnull, WindowData
{
	[Space]
	[SerializeField]
	protected TopPanel topPanel;

	[SerializeField]
	protected RectTransform topPanelRect;

	private Tween _scaleTween;

	private bool _isVisibleTopPanel;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	protected override void AnimationShow(bool animated = true)
	{
	}

	protected override void AnimationHide(bool animated = true)
	{
	}

	protected override void ResetWindow()
	{
	}
}
