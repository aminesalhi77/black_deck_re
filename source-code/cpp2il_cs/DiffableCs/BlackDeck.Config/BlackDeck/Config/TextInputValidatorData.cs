namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class TextInputValidatorData
{
	[SerializeField]
	private TextInputType[] inputTypes; //Field offset: 0x10
	[SerializeField]
	private string specialChars; //Field offset: 0x18
	[SerializeField]
	private bool isSpaceAllow; //Field offset: 0x20

	public TextInputType[] InputTypes
	{
		 get { } //Length: 8
	}

	public bool IsSpaceAllow
	{
		 get { } //Length: 8
	}

	public string SpecialChars
	{
		 get { } //Length: 8
	}

	public TextInputValidatorData() { }

	public TextInputType[] get_InputTypes() { }

	public bool get_IsSpaceAllow() { }

	public string get_SpecialChars() { }

}

