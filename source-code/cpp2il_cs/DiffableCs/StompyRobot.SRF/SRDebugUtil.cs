//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public static class SRDebugUtil
{
	public const int LineBufferCount = 512; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <IsFixedUpdate>k__BackingField; //Field offset: 0x0

	public static bool IsFixedUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		 set { } //Length: 80
	}

	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	public static void Assert(bool condition, string message = null, MonoBehaviour instance = null) { }

	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	public static void AssertNotNull(object value, string message = null, MonoBehaviour instance = null) { }

	[Conditional("UNITY_EDITOR")]
	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	public static void EditorAssert(bool condition, string message = null, MonoBehaviour instance = null) { }

	[Conditional("UNITY_EDITOR")]
	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	public static void EditorAssertNotNull(object value, string message = null, MonoBehaviour instance = null) { }

	[CompilerGenerated]
	public static bool get_IsFixedUpdate() { }

	[CompilerGenerated]
	public static void set_IsFixedUpdate(bool value) { }

}

