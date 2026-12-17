namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
internal class EnhancedStackTrace : StackTrace, IEnumerable<EnhancedStackFrame>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Type, String> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GetMethodDisplayString>b__19_0(Type arg) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public string matchName; //Field offset: 0x10
		[Nullable(0)]
		public Func<MethodInfo, Boolean> <>9__2; //Field offset: 0x18
		[Nullable(0)]
		public Func<ConstructorInfo, Boolean> <>9__3; //Field offset: 0x20
		[Nullable(0)]
		public Func<ConstructorInfo, Boolean> <>9__4; //Field offset: 0x28

		public <>c__DisplayClass21_0() { }

		[NullableContext(0)]
		internal bool <TryResolveGeneratedName>b__0(MethodInfo m) { }

		[NullableContext(0)]
		internal bool <TryResolveGeneratedName>b__1(ConstructorInfo m) { }

		[NullableContext(0)]
		internal bool <TryResolveGeneratedName>b__2(MethodInfo m) { }

		[NullableContext(0)]
		internal bool <TryResolveGeneratedName>b__3(ConstructorInfo m) { }

		[NullableContext(0)]
		internal bool <TryResolveGeneratedName>b__4(ConstructorInfo m) { }

	}

	[NullableContext(0)]
	public enum GeneratedNameKind
	{
		None = 0,
		ThisProxyField = 52,
		HoistedLocalField = 53,
		DisplayClassLocalOrField = 56,
		LambdaMethod = 98,
		LambdaDisplayClass = 99,
		StateMachineType = 100,
		LocalFunction = 103,
		AwaiterField = 117,
		HoistedSynthesizedLocalField = 115,
		StateMachineStateField = 49,
		IteratorCurrentBackingField = 50,
		StateMachineParameterProxyField = 51,
		ReusableHoistedLocalField = 55,
		LambdaCacheField = 57,
		FixedBufferField = 101,
		AnonymousType = 102,
		TransparentIdentifier = 104,
		AnonymousTypeField = 105,
		AutoPropertyBackingField = 107,
		IteratorCurrentThreadIdField = 108,
		IteratorFinallyMethod = 109,
		BaseMethodWrapper = 110,
		AsyncBuilderField = 116,
		DynamicCallSiteContainerType = 111,
		DynamicCallSiteField = 112,
	}

	[Nullable(2)]
	private static readonly Type StackTraceHiddenAttributeType; //Field offset: 0x0
	[Nullable(2)]
	private static readonly Type AsyncIteratorStateMachineAttributeType; //Field offset: 0x8
	private readonly List<EnhancedStackFrame> _frames; //Field offset: 0x28

	public virtual int FrameCount
	{
		 get { } //Length: 72
	}

	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	private static EnhancedStackTrace() { }

	public EnhancedStackTrace(Exception e) { }

	[CompilerGenerated]
	internal static MethodInfo[] <TryResolveStateMachineMethod>g__GetDeclaredMethods|33_0(Type type) { }

	internal void Append(StringBuilder sb) { }

	public virtual int get_FrameCount() { }

	public virtual StackFrame GetFrame(int index) { }

	public virtual StackFrame[] GetFrames() { }

	private static List<EnhancedStackFrame> GetFrames(Exception exception) { }

	public static List<EnhancedStackFrame> GetFrames(StackTrace stackTrace) { }

	private static string GetMatchHint(GeneratedNameKind kind, MethodBase method) { }

	public static ResolvedMethod GetMethodDisplayString(MethodBase originMethod) { }

	private static void GetOrdinal(MethodBase method, ref Nullable<Int32>& ordinal) { }

	private static ResolvedParameter GetParameter(ParameterInfo parameter) { }

	private static string GetPrefix(ParameterInfo parameter) { }

	private static ResolvedParameter GetValueTupleParameter(IList<String> tupleNames, string prefix, string name, Type parameterType) { }

	private static int IndexOfBalancedParenthesis(string str, int openingOffset, char closing) { }

	private static bool IsFSharpAsync(MethodBase method) { }

	private static bool IsStackTraceHidden(MemberInfo memberInfo) { }

	private static bool ShowInStackTrace(MethodBase method) { }

	private override IEnumerator<EnhancedStackFrame> System.Collections.Generic.IEnumerable<System.Diagnostics.EnhancedStackFrame>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

	public static string TryGetFullPath(string filePath) { }

	internal static bool TryParseGeneratedName(string name, out GeneratedNameKind kind, out int openBracketOffset, out int closeBracketOffset) { }

	private static bool TryResolveGeneratedName(ref MethodBase method, out Type type, out string methodName, out string subMethodName, out GeneratedNameKind kind, out Nullable<Int32>& ordinal) { }

	private static bool TryResolveSourceMethod(IEnumerable<MethodBase> candidateMethods, GeneratedNameKind kind, string matchHint, ref MethodBase method, ref Type type, out Nullable<Int32>& ordinal) { }

	private static bool TryResolveStateMachineMethod(ref MethodBase method, out Type declaringType) { }

}

