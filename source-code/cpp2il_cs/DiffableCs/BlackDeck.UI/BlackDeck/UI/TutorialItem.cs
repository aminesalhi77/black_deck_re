namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, IPointerExitHandler
{
	private static readonly List<TutorialItem> _Items; //Field offset: 0x0
	[SerializeField]
	protected string id; //Field offset: 0x20
	[SerializeField]
	protected TutorialBacklightType type; //Field offset: 0x28
	[SerializeField]
	protected ButtonController targetButton; //Field offset: 0x30
	[SerializeField]
	protected Button targetButtonUnity; //Field offset: 0x38
	[SerializeField]
	protected RectTransform targetTransform; //Field offset: 0x40
	[SerializeField]
	protected RectTransform targetButtonTransform; //Field offset: 0x48
	[SerializeField]
	[Space]
	protected List<Behaviour> tutorialObjects; //Field offset: 0x50
	[SerializeField]
	protected List<Canvas> canvases; //Field offset: 0x58
	private List<Int32> canvasesOrder; //Field offset: 0x60
	private bool _targetButtonOriginalState; //Field offset: 0x68
	private bool _canInteract; //Field offset: 0x69
	private Canvas _upCanvas; //Field offset: 0x70
	private bool _removeCanvas; //Field offset: 0x78
	private bool _wasCanvas; //Field offset: 0x79
	private IConfigTutorialItem _item; //Field offset: 0x80
	private Sprite _spriteOriginal; //Field offset: 0x88
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x90
	private string _name; //Field offset: 0x98

	public override string Id
	{
		 get { } //Length: 8
	}

	public private bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public static IReadOnlyList<TutorialItem> Items
	{
		 get { } //Length: 88
	}

	public ButtonController TargetButton
	{
		 get { } //Length: 8
	}

	public RectTransform TargetButtonTransform
	{
		 get { } //Length: 268
	}

	public RectTransform TargetTransform
	{
		 get { } //Length: 8
	}

	public TutorialBacklightType Type
	{
		 get { } //Length: 8
	}

	private static TutorialItem() { }

	public TutorialItem() { }

	public override void Activate(IConfigTutorialItem item, bool canInteract, int order) { }

	private void Awake() { }

	public void CheckRemoveCanvas() { }

	public override void Deactivate() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public bool get_IsActive() { }

	public static IReadOnlyList<TutorialItem> get_Items() { }

	public ButtonController get_TargetButton() { }

	public RectTransform get_TargetButtonTransform() { }

	public RectTransform get_TargetTransform() { }

	public TutorialBacklightType get_Type() { }

	public static void ItemsClear() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void RemoveCanvas() { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	public virtual string ToString() { }

	private void Update() { }

}

