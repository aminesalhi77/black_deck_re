namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class TemplateFormatter : FormatterBase
{
	[Nullable(0)]
	private class Template
	{
		public string name; //Field offset: 0x10
		public string text; //Field offset: 0x18
		[CompilerGenerated]
		private Format <Format>k__BackingField; //Field offset: 0x20

		public Format Format
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public Template() { }

		[CompilerGenerated]
		public Format get_Format() { }

		[CompilerGenerated]
		public void set_Format(Format value) { }

	}

	[SerializeField]
	private List<Template> m_Templates; //Field offset: 0x18
	private IDictionary<String, Format> m_TemplatesDict; //Field offset: 0x20
	private SmartFormatter m_Formatter; //Field offset: 0x28

	public virtual String[] DefaultNames
	{
		 get { } //Length: 188
	}

	public SmartFormatter Formatter
	{
		 get { } //Length: 36
		 set { } //Length: 8
	}

	private IDictionary<String, Format> Templates
	{
		private get { } //Length: 932
	}

	public TemplateFormatter() { }

	public void Clear() { }

	public virtual String[] get_DefaultNames() { }

	public SmartFormatter get_Formatter() { }

	private IDictionary<String, Format> get_Templates() { }

	public virtual void OnAfterDeserialize() { }

	public void Register(string templateName, string template) { }

	public bool Remove(string templateName) { }

	public void set_Formatter(SmartFormatter value) { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

}

