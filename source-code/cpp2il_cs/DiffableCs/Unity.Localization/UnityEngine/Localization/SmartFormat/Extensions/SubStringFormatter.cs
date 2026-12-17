namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class SubStringFormatter : FormatterBase
{
	[NullableContext(0)]
	internal enum SubStringOutOfRangeBehavior
	{
		ReturnEmptyString = 0,
		ReturnStartIndexToEndOfString = 1,
		ThrowException = 2,
	}

	[SerializeField]
	private char m_ParameterDelimiter; //Field offset: 0x18
	[SerializeField]
	private string m_NullDisplayString; //Field offset: 0x20
	[SerializeField]
	private SubStringOutOfRangeBehavior m_OutOfRangeBehavior; //Field offset: 0x28

	public virtual String[] DefaultNames
	{
		 get { } //Length: 136
	}

	public string NullDisplayString
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SubStringOutOfRangeBehavior OutOfRangeBehavior
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public char ParameterDelimiter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SubStringFormatter() { }

	public virtual String[] get_DefaultNames() { }

	public string get_NullDisplayString() { }

	public SubStringOutOfRangeBehavior get_OutOfRangeBehavior() { }

	public char get_ParameterDelimiter() { }

	public void set_NullDisplayString(string value) { }

	public void set_OutOfRangeBehavior(SubStringOutOfRangeBehavior value) { }

	public void set_ParameterDelimiter(char value) { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

}

