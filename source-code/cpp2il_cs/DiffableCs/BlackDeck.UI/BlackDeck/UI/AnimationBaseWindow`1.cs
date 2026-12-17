namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class AnimationBaseWindow : BaseWindowWithData<T>
{
	protected float TimeScale; //Field offset: 0x0
	protected bool AnimationPlayed; //Field offset: 0x0
	private readonly List<Tween> _animations; //Field offset: 0x0

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	protected AnimationBaseWindow`1() { }

	protected void AddAnimation(Tween anim) { }

	protected virtual void AfterClose() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	protected override void PlayAnimation() { }

	protected override void ResetTimeScale() { }

	protected virtual void ResetWindow() { }

	public virtual void Show(bool animated = true, bool noUseTimeScale = false) { }

	protected override void StopAnimations() { }

	protected override void UpTimeScale() { }

}

