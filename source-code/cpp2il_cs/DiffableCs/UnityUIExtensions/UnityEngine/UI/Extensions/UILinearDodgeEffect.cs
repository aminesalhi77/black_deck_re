namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UILinearDodgeEffect")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class UILinearDodgeEffect : MonoBehaviour
{
	[Nullable(1)]
	private MaskableGraphic mGraphic; //Field offset: 0x20

	public UILinearDodgeEffect() { }

	public void OnValidate() { }

	public void SetMaterial() { }

	private void Start() { }

}

