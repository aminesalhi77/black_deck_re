namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UIImageCrop")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class UIImageCrop : MonoBehaviour
{
	private MaskableGraphic mGraphic; //Field offset: 0x20
	private Material mat; //Field offset: 0x28
	private int XCropProperty; //Field offset: 0x30
	private int YCropProperty; //Field offset: 0x34
	public float XCrop; //Field offset: 0x38
	public float YCrop; //Field offset: 0x3C

	public UIImageCrop() { }

	public void OnValidate() { }

	public void SetMaterial() { }

	public void SetXCrop(float xcrop) { }

	public void SetYCrop(float ycrop) { }

	private void Start() { }

}

