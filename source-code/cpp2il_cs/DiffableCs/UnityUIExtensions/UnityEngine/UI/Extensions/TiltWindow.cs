namespace UnityEngine.UI.Extensions;

public class TiltWindow : MonoBehaviour, IDragHandler, IEventSystemHandler
{
	public Vector2 range; //Field offset: 0x20
	[Nullable(1)]
	private Transform mTrans; //Field offset: 0x28
	private Quaternion mStart; //Field offset: 0x30
	private Vector2 mRot; //Field offset: 0x40
	private Vector2 m_screenPos; //Field offset: 0x48

	public TiltWindow() { }

	[NullableContext(1)]
	public override void OnDrag(PointerEventData eventData) { }

	private void Start() { }

	private void Update() { }

}

