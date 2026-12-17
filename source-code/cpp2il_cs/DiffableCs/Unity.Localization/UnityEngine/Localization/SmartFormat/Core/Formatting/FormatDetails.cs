namespace UnityEngine.Localization.SmartFormat.Core.Formatting;

[Nullable(0)]
[NullableContext(1)]
public class FormatDetails
{
	[CompilerGenerated]
	private SmartFormatter <Formatter>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Format <OriginalFormat>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IList<Object> <OriginalArgs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private FormatCache <FormatCache>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private IFormatProvider <Provider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private IOutput <Output>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private FormattingException <FormattingException>k__BackingField; //Field offset: 0x40

	public private FormatCache FormatCache
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private SmartFormatter Formatter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FormattingException FormattingException
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private IList<Object> OriginalArgs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private Format OriginalFormat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private IOutput Output
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private IFormatProvider Provider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SmartSettings Settings
	{
		 get { } //Length: 28
	}

	public FormatDetails() { }

	internal void Clear() { }

	[CompilerGenerated]
	public FormatCache get_FormatCache() { }

	[CompilerGenerated]
	public SmartFormatter get_Formatter() { }

	[CompilerGenerated]
	public FormattingException get_FormattingException() { }

	[CompilerGenerated]
	public IList<Object> get_OriginalArgs() { }

	[CompilerGenerated]
	public Format get_OriginalFormat() { }

	[CompilerGenerated]
	public IOutput get_Output() { }

	[CompilerGenerated]
	public IFormatProvider get_Provider() { }

	public SmartSettings get_Settings() { }

	public void Init(SmartFormatter formatter, Format originalFormat, IList<Object> originalArgs, FormatCache formatCache, IFormatProvider provider, IOutput output) { }

	[CompilerGenerated]
	private void set_FormatCache(FormatCache value) { }

	[CompilerGenerated]
	private void set_Formatter(SmartFormatter value) { }

	[CompilerGenerated]
	public void set_FormattingException(FormattingException value) { }

	[CompilerGenerated]
	private void set_OriginalArgs(IList<Object> value) { }

	[CompilerGenerated]
	private void set_OriginalFormat(Format value) { }

	[CompilerGenerated]
	private void set_Output(IOutput value) { }

	[CompilerGenerated]
	private void set_Provider(IFormatProvider value) { }

}

