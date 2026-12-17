namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/SoftMaskScript")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class SoftMaskScript : MonoBehaviour
{
	private Material mat; //Field offset: 0x20
	private Canvas cachedCanvas; //Field offset: 0x28
	private Transform cachedCanvasTransform; //Field offset: 0x30
	private readonly Vector3[] m_WorldCorners; //Field offset: 0x38
	private readonly Vector3[] m_CanvasCorners; //Field offset: 0x40
	[Tooltip("The area that is to be used as the container.")]
	public RectTransform MaskArea; //Field offset: 0x48
	[Tooltip("Texture to be used to do the soft alpha")]
	public Texture AlphaMask; //Field offset: 0x50
	[Range(0, 1)]
	[Tooltip("At what point to apply the alpha min range 0-1")]
	public float CutOff; //Field offset: 0x58
	[Tooltip("Implement a hard blend based on the Cutoff")]
	public bool HardBlend; //Field offset: 0x5C
	[Tooltip("Flip the masks alpha value")]
	public bool FlipAlphaMask; //Field offset: 0x5D
	[Tooltip("If a different Mask Scaling Rect is given, and this value is true, the area around the mask will not be clipped")]
	public bool DontClipMaskScalingRect; //Field offset: 0x5E
	private Vector2 maskOffset; //Field offset: 0x60
	private Vector2 maskScale; //Field offset: 0x68

	public SoftMaskScript() { }

	public Rect GetCanvasRect() { }

	private void SetMask() { }

	private void Start() { }

	private void Update() { }

}

