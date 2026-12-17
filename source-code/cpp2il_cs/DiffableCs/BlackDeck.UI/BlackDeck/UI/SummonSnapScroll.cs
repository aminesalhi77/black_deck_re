namespace BlackDeck.UI;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class SummonSnapScroll : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass42_0() { }

		internal bool <GoToCard>b__0(IConfigCard x) { }

	}

	private static int maxLoopSize; //Field offset: 0x0
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x30
	[SerializeField]
	[Space]
	private float snapSpeed; //Field offset: 0x38
	[SerializeField]
	private float stopVelocity; //Field offset: 0x3C
	[SerializeField]
	[Space]
	private float scaleMin; //Field offset: 0x40
	[SerializeField]
	private float scaleMax; //Field offset: 0x44
	[SerializeField]
	private float scaleSpeed; //Field offset: 0x48
	[SerializeField]
	private float scaleOffset; //Field offset: 0x4C
	[SerializeField]
	[Space]
	private float offsetY; //Field offset: 0x50
	[SerializeField]
	private float spacing; //Field offset: 0x54
	[SerializeField]
	[Space]
	private bool autoScrolling; //Field offset: 0x58
	[SerializeField]
	private float autoScrollingSpeed; //Field offset: 0x5C
	[CompilerGenerated]
	private Action<Int32> OnObjectChangedIndex; //Field offset: 0x60
	private readonly List<SummonCardBaseUI> _objects; //Field offset: 0x68
	private readonly List<IConfigCard> _summonCardsConfigs; //Field offset: 0x70
	private bool _loopAvailable; //Field offset: 0x78
	private bool _dragging; //Field offset: 0x79
	private bool _scrolling; //Field offset: 0x7A
	private bool _needOrderUpdate; //Field offset: 0x7B
	private RectTransform _content; //Field offset: 0x80
	private Vector2 _contentVector; //Field offset: 0x88
	private int _objectID; //Field offset: 0x90
	private int _prevObjectID; //Field offset: 0x94
	private int _realObjectID; //Field offset: 0x98
	private int _objectCenter; //Field offset: 0x9C
	private int _objectCount; //Field offset: 0xA0
	private int _configCount; //Field offset: 0xA4
	private Vector2[] _objectsScale; //Field offset: 0xA8
	private int _scrollTarget; //Field offset: 0xB0
	private float _timer; //Field offset: 0xB4
	private float _scrollSpeed; //Field offset: 0xB8
	private int _tapState; //Field offset: 0xBC
	private string _elementPoolTag; //Field offset: 0xC0

	public event Action<Int32> OnObjectChangedIndex
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	private static SummonSnapScroll() { }

	public SummonSnapScroll() { }

	[CompilerGenerated]
	public void add_OnObjectChangedIndex(Action<Int32> value) { }

	private float CalcSize(RectTransform rect) { }

	private void FindTarget() { }

	public void GoToCard(string cardId) { }

	public void GoToObject(int id, bool ignoreScrolling = false) { }

	private void NextObject(ref int id) { }

	private void ObjectChanged(bool fast = false) { }

	private void PrevObject(ref int id) { }

	[CompilerGenerated]
	public void remove_OnObjectChangedIndex(Action<Int32> value) { }

	private void ScrollToID(int id) { }

	public void Setup(string elementPoolTag, IReadOnlyList<IConfigCard> summonConfig, Vector2 objectSize, bool enableLoop = true) { }

	private void SetupObject(SummonCardBaseUI obj, int id) { }

	private void Update() { }

	private void UpdateObject(CardBaseUI obj) { }

	private void UpdateOrder() { }

	private void UpdatePosition() { }

}

