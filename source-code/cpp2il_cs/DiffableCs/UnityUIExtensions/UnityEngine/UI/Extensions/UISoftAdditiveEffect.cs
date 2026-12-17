namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UISoftAdditiveEffect")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class UISoftAdditiveEffect : MonoBehaviour
{
	[Nullable(1)]
	private MaskableGraphic mGraphic; //Field offset: 0x20

	public UISoftAdditiveEffect() { }

	public void OnValidate() { }

	public void SetMaterial() { }

	private void Start() { }

}

