namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class ReflectionSource : ISource
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public string selector; //Field offset: 0x10
		[Nullable(0)]
		public ISelectorInfo selectorInfo; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <TryEvaluateSelector>b__0(MemberInfo m) { }

	}

	private static readonly Object[] k_Empty; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 0, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, null, "field", "method"})]
	private Dictionary<ValueTuple`2<Type, String>, ValueTuple`2<FieldInfo, MethodInfo>> m_TypeCache; //Field offset: 0x10

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 0, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, null, "field", "method"})]
	private Dictionary<ValueTuple`2<Type, String>, ValueTuple`2<FieldInfo, MethodInfo>> TypeCache
	{
		private get { } //Length: 132
	}

	private static ReflectionSource() { }

	public ReflectionSource(SmartFormatter formatter) { }

	private Dictionary<ValueTuple`2<Type, String>, ValueTuple`2<FieldInfo, MethodInfo>> get_TypeCache() { }

	public override bool TryEvaluateSelector(ISelectorInfo selectorInfo) { }

}

