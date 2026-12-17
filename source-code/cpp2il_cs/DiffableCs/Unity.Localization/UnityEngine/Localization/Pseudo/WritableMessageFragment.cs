namespace UnityEngine.Localization.Pseudo;

[DebuggerDisplay("Writable: {Text}")]
[Nullable(0)]
[NullableContext(1)]
public class WritableMessageFragment : MessageFragment
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WritableMessageFragment <.cctor>b__5_0() { }

	}

	internal static readonly ObjectPool<WritableMessageFragment> Pool; //Field offset: 0x0

	public string Text
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	private static WritableMessageFragment() { }

	public WritableMessageFragment() { }

	public string get_Text() { }

	public void set_Text(string value) { }

}

