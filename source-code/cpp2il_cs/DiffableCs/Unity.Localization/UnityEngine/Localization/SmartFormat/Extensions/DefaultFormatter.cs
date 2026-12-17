namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class DefaultFormatter : FormatterBase
{

	public virtual String[] DefaultNames
	{
		 get { } //Length: 240
	}

	public DefaultFormatter() { }

	public virtual String[] get_DefaultNames() { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

}

