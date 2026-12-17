namespace Coffee.UIExtensions;

[AddComponentMenu("UI/Unmask/UnmaskRaycastFilter", 2)]
[Nullable(0)]
[NullableContext(1)]
public class UnmaskRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
{
	[SerializeField]
	[Tooltip("Target unmask component. The ray passes through the unmasked rectangle.")]
	private Unmask m_TargetUnmask; //Field offset: 0x20

	public Unmask targetUnmask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UnmaskRaycastFilter() { }

	public Unmask get_targetUnmask() { }

	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	private void OnEnable() { }

	public void set_targetUnmask(Unmask value) { }

}

