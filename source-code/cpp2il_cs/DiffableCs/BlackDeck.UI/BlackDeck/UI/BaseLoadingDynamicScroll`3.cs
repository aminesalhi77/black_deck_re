namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseLoadingDynamicScroll : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public TController loadingPrev; //Field offset: 0x0

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <UpdateGrid>b__0(TController c) { }

	}

	[CompilerGenerated]
	private Action<Boolean> OnLoadingStart; //Field offset: 0x0
	[SerializeField]
	private TGrid dynamicGrid; //Field offset: 0x0
	[SerializeField]
	private LoadingScroll loadingScroll; //Field offset: 0x0
	private Func<IEnumerable`1<TController>> _controllersFunc; //Field offset: 0x0
	private Func<String> _prevCursorFunc; //Field offset: 0x0
	private Func<String> _nextCursorFunc; //Field offset: 0x0
	private Func<Boolean> _autoLoadPrevFunc; //Field offset: 0x0
	private Func<Boolean> _autoLoadNextFunc; //Field offset: 0x0
	private List<TController> _controllers; //Field offset: 0x0

	public event Action<Boolean> OnLoadingStart
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public TGrid DynamicGrid
	{
		 get { } //Length: 8
	}

	public LoadingScroll LoadingScroll
	{
		 get { } //Length: 8
	}

	protected BaseLoadingDynamicScroll`3() { }

	[CompilerGenerated]
	public void add_OnLoadingStart(Action<Boolean> value) { }

	private float CalculateShift(TController firstElement, bool isLoadingPrev, TController loadingPrev) { }

	protected abstract TController CreateLoadingElement(bool isNext) { }

	public TGrid get_DynamicGrid() { }

	public LoadingScroll get_LoadingScroll() { }

	private void OnLoadingNext() { }

	private void OnLoadingPrev() { }

	[CompilerGenerated]
	public void remove_OnLoadingStart(Action<Boolean> value) { }

	public virtual void ResetElement() { }

	public void Setup(Func<IEnumerable`1<TController>> controllersFunc, Func<String> prevCursorFunc, Func<String> nextCursorFunc, Func<Boolean> autoLoadPrevFunc = null, Func<Boolean> autoLoadNextFunc = null) { }

	public void UpdateGrid() { }

}

