namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Raycast Mask")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Image))]
[RequireComponent(typeof(RectTransform))]
public class RaycastMask : MonoBehaviour, ICanvasRaycastFilter
{
	private Image _image; //Field offset: 0x20
	private Sprite _sprite; //Field offset: 0x28

	public RaycastMask() { }

	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	private void Start() { }

}

