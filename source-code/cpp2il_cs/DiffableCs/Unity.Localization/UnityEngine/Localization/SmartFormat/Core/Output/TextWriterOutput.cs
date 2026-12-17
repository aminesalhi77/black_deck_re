namespace UnityEngine.Localization.SmartFormat.Core.Output;

[Nullable(0)]
[NullableContext(1)]
public class TextWriterOutput : IOutput
{
	[CompilerGenerated]
	private readonly TextWriter <Output>k__BackingField; //Field offset: 0x10

	public TextWriter Output
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TextWriterOutput(TextWriter output) { }

	[CompilerGenerated]
	public TextWriter get_Output() { }

	public override void Write(string text, IFormattingInfo formattingInfo) { }

	public override void Write(string text, int startIndex, int length, IFormattingInfo formattingInfo) { }

}

