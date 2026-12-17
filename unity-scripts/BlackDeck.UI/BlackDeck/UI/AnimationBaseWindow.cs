using System.Collections.Generic;
using DG.Tweening;

namespace BlackDeck.UI;

public abstract class AnimationBaseWindow<T> : BaseWindowWithData<T> where T : notnull, WindowData
{
	protected float TimeScale;

	protected bool AnimationPlayed;

	private readonly List<Tween> _animations;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void Show(bool animated = true, bool noUseTimeScale = false)
	{
	}

	protected virtual void PlayAnimation()
	{
	}

	protected virtual void StopAnimations()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	protected void AddAnimation(Tween anim)
	{
	}

	protected virtual void UpTimeScale()
	{
	}

	protected virtual void ResetTimeScale()
	{
	}

	protected override void ResetWindow()
	{
	}
}
