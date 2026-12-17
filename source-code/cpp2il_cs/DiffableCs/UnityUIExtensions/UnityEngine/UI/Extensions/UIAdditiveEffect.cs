namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UIAdditiveEffect")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class UIAdditiveEffect : MonoBehaviour
{
	[Nullable(1)]
	private MaskableGraphic mGraphic; //Field offset: 0x20

	public UIAdditiveEffect() { }

	public void OnValidate() { }

	public void SetMaterial() { }

	private void Start() { }

}

