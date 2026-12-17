namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BaseElement : MonoBehaviour, IBaseElement, ICreatable
{
	private bool _isCreate; //Field offset: 0x20
	private RectTransform _rect; //Field offset: 0x28

	public override bool IsCreate
	{
		 get { } //Length: 8
	}

	public private override RectTransform Rect
	{
		 get { } //Length: 132
		private set { } //Length: 8
	}

	public BaseElement() { }

	protected override void Awake() { }

	public override bool get_IsCreate() { }

	public override RectTransform get_Rect() { }

	public override void OnCreate() { }

	public override void ResetElement() { }

	private void set_Rect(RectTransform value) { }

	public override void SetName(string value) { }

	protected void SetRect() { }

	public virtual string ToString() { }

}

