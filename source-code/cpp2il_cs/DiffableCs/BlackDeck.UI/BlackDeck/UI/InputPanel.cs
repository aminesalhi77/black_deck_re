namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class InputPanel : BaseElement
{
	[SerializeField]
	private TMP_InputField inputField; //Field offset: 0x30
	[SerializeField]
	private TMP_Text charactersLeftText; //Field offset: 0x38
	private int _maxCharacters; //Field offset: 0x40
	[CompilerGenerated]
	private Action OnChanged; //Field offset: 0x48

	public event Action OnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public TMP_InputField InputField
	{
		 get { } //Length: 8
	}

	public string InputText
	{
		 get { } //Length: 28
	}

	public InputPanel() { }

	[CompilerGenerated]
	public void add_OnChanged(Action value) { }

	public TMP_InputField get_InputField() { }

	public string get_InputText() { }

	public void OnInputChanged() { }

	[CompilerGenerated]
	public void remove_OnChanged(Action value) { }

	public virtual void ResetElement() { }

	public void Setup(int maxCharacters, string inputText = "") { }

}

