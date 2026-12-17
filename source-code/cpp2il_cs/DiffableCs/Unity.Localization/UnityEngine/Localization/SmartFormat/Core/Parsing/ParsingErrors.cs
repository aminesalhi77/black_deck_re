namespace UnityEngine.Localization.SmartFormat.Core.Parsing;

[Nullable(0)]
[NullableContext(1)]
public class ParsingErrors : Exception
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ParsingIssue, String> <>9__9_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ParsingIssue, String> <>9__11_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <get_Message>b__11_0(ParsingIssue i) { }

		[NullableContext(0)]
		internal string <get_MessageShort>b__9_0(ParsingIssue i) { }

	}

	[Nullable(0)]
	internal class ParsingIssue
	{
		[CompilerGenerated]
		private readonly int <Index>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <Length>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly string <Issue>k__BackingField; //Field offset: 0x18

		public int Index
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public string Issue
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public int Length
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ParsingIssue(string issue, int index, int length) { }

		[CompilerGenerated]
		public int get_Index() { }

		[CompilerGenerated]
		public string get_Issue() { }

		[CompilerGenerated]
		public int get_Length() { }

	}

	private Format result; //Field offset: 0x90
	[CompilerGenerated]
	private readonly List<ParsingIssue> <Issues>k__BackingField; //Field offset: 0x98

	public bool HasIssues
	{
		 get { } //Length: 80
	}

	public List<ParsingIssue> Issues
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual string Message
	{
		 get { } //Length: 1372
	}

	public string MessageShort
	{
		 get { } //Length: 552
	}

	public ParsingErrors() { }

	public void AddIssue(string issue, int startIndex, int endIndex) { }

	public void Clear() { }

	public bool get_HasIssues() { }

	[CompilerGenerated]
	public List<ParsingIssue> get_Issues() { }

	public virtual string get_Message() { }

	public string get_MessageShort() { }

	public void Init(Format result) { }

}

