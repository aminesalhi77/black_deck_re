namespace SRDebugger.UI;

[Nullable(0)]
[NullableContext(1)]
public class MobileMenuController : SRMonoBehaviourEx
{
	private Button _closeButton; //Field offset: 0x30
	[SerializeField]
	private float _maxMenuWidth; //Field offset: 0x38
	[SerializeField]
	private float _peekAmount; //Field offset: 0x3C
	private float _targetXPosition; //Field offset: 0x40
	[RequiredField]
	public RectTransform Content; //Field offset: 0x48
	[RequiredField]
	public RectTransform Menu; //Field offset: 0x50
	[RequiredField]
	public Button OpenButton; //Field offset: 0x58
	[RequiredField]
	public SRTabController TabController; //Field offset: 0x60

	public float MaxMenuWidth
	{
		 get { } //Length: 8
	}

	public float PeekAmount
	{
		 get { } //Length: 8
	}

	public MobileMenuController() { }

	[ContextMenu("Close")]
	public void Close() { }

	private void CloseButtonClicked() { }

	private void CreateCloseButton() { }

	public float get_MaxMenuWidth() { }

	public float get_PeekAmount() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[ContextMenu("Open")]
	public void Open() { }

	private void SetRectSize(RectTransform rect) { }

	private void TabControllerOnActiveTabChanged(SRTabController srTabController, SRTab srTab) { }

	protected virtual void Update() { }

}

