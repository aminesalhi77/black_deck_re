namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UIMultiplyEffect")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class UIMultiplyEffect : MonoBehaviour
{
	[Nullable(1)]
	private MaskableGraphic mGraphic; //Field offset: 0x20

	public UIMultiplyEffect() { }

	public void OnValidate() { }

	public void SetMaterial() { }

	private void Start() { }

}

