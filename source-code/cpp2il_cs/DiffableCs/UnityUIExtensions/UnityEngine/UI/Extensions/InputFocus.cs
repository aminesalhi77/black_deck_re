namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/InputFocus")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(InputField))]
public class InputFocus : MonoBehaviour
{
	protected InputField _inputField; //Field offset: 0x20
	public bool _ignoreNextActivation; //Field offset: 0x28

	public InputFocus() { }

	public void buttonPressed() { }

	public void OnEndEdit(string textString) { }

	private void Start() { }

	private void Update() { }

}

