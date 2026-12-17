namespace SRF.Helpers;

[Nullable(0)]
[NullableContext(1)]
public sealed class MethodReference
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public MethodInfo method; //Field offset: 0x10
		[Nullable(0)]
		public object target; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal object <.ctor>b__0(Object[] o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public Action action; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal object <op_Implicit>b__0(Object[] args) { }

	}

	private readonly Func<Object[], Object> _method; //Field offset: 0x10

	public MethodReference(object target, MethodInfo method) { }

	public MethodReference(Func<Object[], Object> method) { }

	public object Invoke(Object[] parameters) { }

	public static MethodReference op_Implicit(Action action) { }

}

