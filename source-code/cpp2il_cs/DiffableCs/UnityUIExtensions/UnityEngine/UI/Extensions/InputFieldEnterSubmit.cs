namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Input Field Submit")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(InputField))]
public class InputFieldEnterSubmit : MonoBehaviour
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal class EnterSubmitEvent : UnityEvent<String>
	{

		public EnterSubmitEvent() { }

	}

	public EnterSubmitEvent EnterSubmit; //Field offset: 0x20
	public bool defocusInput; //Field offset: 0x28
	private InputField _input; //Field offset: 0x30

	public InputFieldEnterSubmit() { }

	private void Awake() { }

	public void OnEndEdit(string txt) { }

}

