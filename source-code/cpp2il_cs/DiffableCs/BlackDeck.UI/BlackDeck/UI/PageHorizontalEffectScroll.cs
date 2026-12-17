namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(2)]
public class PageHorizontalEffectScroll : EffectScroll
{
	[SerializeField]
	private float transitionTime; //Field offset: 0x144
	[CompilerGenerated]
	private Action<Int32> OnPageChanged; //Field offset: 0x148
	[CompilerGenerated]
	private Action OnScrollChangeStart; //Field offset: 0x150
	[CompilerGenerated]
	private Action OnScrollChangeEnd; //Field offset: 0x158
	private int _pageCount; //Field offset: 0x160
	private int _currentPage; //Field offset: 0x164
	private float _pageNormalizedSize; //Field offset: 0x168
	private bool _isDragging; //Field offset: 0x16C
	[Nullable(1)]
	private Tween _tween; //Field offset: 0x170

	public event Action<Int32> OnPageChanged
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event Action OnScrollChangeEnd
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event Action OnScrollChangeStart
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public int CurrentPage
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public int PageCount
	{
		 get { } //Length: 8
		 set { } //Length: 60
	}

	public PageHorizontalEffectScroll() { }

	[CompilerGenerated]
	public void add_OnPageChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public void add_OnScrollChangeEnd(Action value) { }

	[CompilerGenerated]
	public void add_OnScrollChangeStart(Action value) { }

	public int get_CurrentPage() { }

	public int get_PageCount() { }

	private float GetHorizontalNormalizedPosition() { }

	private float GetHorizontalNormalizedPositionForPage(int page) { }

	[NullableContext(1)]
	public virtual void OnBeginDrag(PointerEventData eventData) { }

	[NullableContext(1)]
	public virtual void OnEndDrag(PointerEventData eventData) { }

	private void OnTweenCompleteHandler() { }

	[CompilerGenerated]
	public void remove_OnPageChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public void remove_OnScrollChangeEnd(Action value) { }

	[CompilerGenerated]
	public void remove_OnScrollChangeStart(Action value) { }

	public void set_CurrentPage(int value) { }

	public void set_PageCount(int value) { }

	private void SetCurrentPage(int value) { }

	private void SetHorizontalNormalizedPosition(float value) { }

	private void SetPageCount(int value) { }

	private void ThrowToPage(int page) { }

}

