namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ChapterUnlockWindow : AnimationBaseWindow<WindowData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static TweenCallback <>9__26_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Action1>b__26_0() { }

	}

	private const string RootText = "PopUps.Unlock"; //Field offset: 0x0
	private const string NextText = "PopUps.Unlock.Next"; //Field offset: 0x0
	private const string NewChapterText = "PopUps.Unlock.NewChapter"; //Field offset: 0x0
	private const string UnlockText = "PopUps.Unlock.Unlock"; //Field offset: 0x0
	[Header("Unique")]
	[SerializeField]
	[Space]
	private CanvasGroup mainCanvasGroup; //Field offset: 0x130
	[SerializeField]
	private CanvasGroup shadowCanvasGroup; //Field offset: 0x138
	[SerializeField]
	private CanvasGroup iconFXCanvasGroup; //Field offset: 0x140
	[SerializeField]
	private CanvasGroup iconCanvasGroup; //Field offset: 0x148
	[SerializeField]
	private CanvasGroup lineFXCanvasGroup; //Field offset: 0x150
	[SerializeField]
	private CanvasGroup lineCanvasGroup; //Field offset: 0x158
	[SerializeField]
	private CanvasGroup buttonCanvasGroup; //Field offset: 0x160
	[SerializeField]
	[Space]
	private TextMeshProUGUI newChapterText; //Field offset: 0x168
	[SerializeField]
	private TextMeshProUGUI unlockedText; //Field offset: 0x170
	[SerializeField]
	[Space]
	private RectTransform button; //Field offset: 0x178
	[SerializeField]
	private TextMeshProUGUI buttonText; //Field offset: 0x180
	private bool _isClose; //Field offset: 0x188
	[CompilerGenerated]
	private Action <ButtonAction>k__BackingField; //Field offset: 0x190

	public Action ButtonAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ChapterUnlockWindow() { }

	[CompilerGenerated]
	private void <CloseAction>b__30_0() { }

	private void Action1() { }

	private void Action2() { }

	private void Action3() { }

	public void Close() { }

	private void CloseAction() { }

	[CompilerGenerated]
	public Action get_ButtonAction() { }

	public virtual WindowType get_WindowType() { }

	public void OnButtonClick() { }

	protected virtual void OnOpen() { }

	protected virtual void PlayAnimation() { }

	protected virtual void ResetWindow() { }

	[CompilerGenerated]
	public void set_ButtonAction(Action value) { }

}

