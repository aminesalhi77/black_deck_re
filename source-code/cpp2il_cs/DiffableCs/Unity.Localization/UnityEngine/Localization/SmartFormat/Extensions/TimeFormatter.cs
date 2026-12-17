namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class TimeFormatter : FormatterBase
{
	[SerializeField]
	private TimeSpanFormatOptions m_DefaultFormatOptions; //Field offset: 0x18
	private string m_DefaultTwoLetterIsoLanguageName; //Field offset: 0x20

	public TimeSpanFormatOptions DefaultFormatOptions
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual String[] DefaultNames
	{
		 get { } //Length: 292
	}

	public string DefaultTwoLetterISOLanguageName
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public TimeFormatter() { }

	public TimeSpanFormatOptions get_DefaultFormatOptions() { }

	public virtual String[] get_DefaultNames() { }

	public string get_DefaultTwoLetterISOLanguageName() { }

	private TimeTextInfo GetTimeTextInfo(IFormatProvider provider) { }

	public void set_DefaultFormatOptions(TimeSpanFormatOptions value) { }

	public void set_DefaultTwoLetterISOLanguageName(string value) { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

}

