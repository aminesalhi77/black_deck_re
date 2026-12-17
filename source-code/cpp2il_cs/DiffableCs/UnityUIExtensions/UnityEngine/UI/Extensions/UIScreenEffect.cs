namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UIScreenEffect")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class UIScreenEffect : MonoBehaviour
{
	[Nullable(1)]
	private MaskableGraphic mGraphic; //Field offset: 0x20

	public UIScreenEffect() { }

	public void OnValidate() { }

	public void SetMaterial() { }

	private void Start() { }

}

