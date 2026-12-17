namespace Coffee.UIExtensions;

[AddComponentMenu("UI/Unmask/Unmask", 1)]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class Unmask : MonoBehaviour, IMaterialModifier
{
	private static readonly Vector2 s_Center; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Fit graphic's transform to target transform.")]
	private RectTransform m_FitTarget; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Fit graphic's transform to target transform on LateUpdate every frame.")]
	private bool m_FitOnLateUpdate; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Unmask affects only for children.")]
	private bool m_OnlyForChildren; //Field offset: 0x29
	[SerializeField]
	[Tooltip("Show the graphic that is associated with the unmask render area.")]
	private bool m_ShowUnmaskGraphic; //Field offset: 0x2A
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Edge smoothing.")]
	private float m_EdgeSmoothing; //Field offset: 0x2C
	private Material _unmaskMaterial; //Field offset: 0x30
	private Material _revertUnmaskMaterial; //Field offset: 0x38
	private MaskableGraphic _graphic; //Field offset: 0x40

	public float edgeSmoothing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool fitOnLateUpdate
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public RectTransform fitTarget
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public MaskableGraphic graphic
	{
		 get { } //Length: 112
	}

	public bool onlyForChildren
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool showUnmaskGraphic
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	private static Unmask() { }

	public Unmask() { }

	public void FitTo(RectTransform target) { }

	public float get_edgeSmoothing() { }

	public bool get_fitOnLateUpdate() { }

	public RectTransform get_fitTarget() { }

	public MaskableGraphic get_graphic() { }

	public bool get_onlyForChildren() { }

	public bool get_showUnmaskGraphic() { }

	public override Material GetModifiedMaterial(Material baseMaterial) { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_edgeSmoothing(float value) { }

	public void set_fitOnLateUpdate(bool value) { }

	public void set_fitTarget(RectTransform value) { }

	public void set_onlyForChildren(bool value) { }

	public void set_showUnmaskGraphic(bool value) { }

	private void SetDirty() { }

	private static void Smoothing(MaskableGraphic graphic, float smooth) { }

}

