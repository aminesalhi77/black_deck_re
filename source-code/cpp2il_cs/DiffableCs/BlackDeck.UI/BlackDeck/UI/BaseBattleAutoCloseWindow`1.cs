namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class BaseBattleAutoCloseWindow : BaseWindowWithData<TData>
{
	[SerializeField]
	private CanvasGroup mainGroup; //Field offset: 0x0
	protected IFeatureBattle FeatureBattle; //Field offset: 0x0
	private bool _isClose; //Field offset: 0x0
	private Tween _autoClose; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsOpen>k__BackingField; //Field offset: 0x0

	public private bool IsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	protected virtual SoundName SoundClose
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	protected BaseBattleAutoCloseWindow`1() { }

	[CompilerGenerated]
	private void <AfterShow>b__16_0() { }

	protected override void AfterHide() { }

	protected override void AfterShow() { }

	public void Close() { }

	[CompilerGenerated]
	public bool get_IsOpen() { }

	protected virtual SoundName get_SoundClose() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[CompilerGenerated]
	private void set_IsOpen(bool value) { }

	public virtual void Show(bool animated = true, bool noUseTimeScale = false) { }

}

