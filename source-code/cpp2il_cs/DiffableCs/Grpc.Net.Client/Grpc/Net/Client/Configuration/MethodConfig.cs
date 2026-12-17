namespace Grpc.Net.Client.Configuration;

[Nullable(0)]
[NullableContext(1)]
public sealed class MethodConfig : ConfigObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<MethodName, Object> <>9__6_3; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<Object, MethodName> <>9__6_4; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 2, 1, 1})]
		public static Func<IList`1<Object>, Values`2<MethodName, Object>> <>9__6_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 1, 2})]
		public static Func<IDictionary`2<String, Object>, RetryPolicy> <>9__6_1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 1, 2})]
		public static Func<IDictionary`2<String, Object>, HedgingPolicy> <>9__6_2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<MethodName, Object> <>9__7_3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<Object, MethodName> <>9__7_4; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 2, 1, 1})]
		public static Func<IList`1<Object>, Values`2<MethodName, Object>> <>9__7_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 1, 2})]
		public static Func<IDictionary`2<String, Object>, RetryPolicy> <>9__7_1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 1, 2})]
		public static Func<IDictionary`2<String, Object>, HedgingPolicy> <>9__7_2; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal Values<MethodName, Object> <.ctor>b__6_0(IList<Object> i) { }

		[NullableContext(2)]
		internal RetryPolicy <.ctor>b__6_1(IDictionary<String, Object> i) { }

		[NullableContext(2)]
		internal HedgingPolicy <.ctor>b__6_2(IDictionary<String, Object> i) { }

		internal object <.ctor>b__6_3(MethodName s) { }

		internal MethodName <.ctor>b__6_4(object s) { }

		internal Values<MethodName, Object> <.ctor>b__7_0(IList<Object> i) { }

		[NullableContext(2)]
		internal RetryPolicy <.ctor>b__7_1(IDictionary<String, Object> i) { }

		[NullableContext(2)]
		internal HedgingPolicy <.ctor>b__7_2(IDictionary<String, Object> i) { }

		internal object <.ctor>b__7_3(MethodName s) { }

		internal MethodName <.ctor>b__7_4(object s) { }

	}

	private ConfigProperty<Values`2<MethodName, Object>, IList`1<Object>> _names; //Field offset: 0x18
	private ConfigProperty<RetryPolicy, IDictionary`2<String, Object>> _retryPolicy; //Field offset: 0x20
	private ConfigProperty<HedgingPolicy, IDictionary`2<String, Object>> _hedgingPolicy; //Field offset: 0x28

	[Nullable(2)]
	public HedgingPolicy HedgingPolicy
	{
		[NullableContext(2)]
		 get { } //Length: 84
	}

	public IList<MethodName> Names
	{
		 get { } //Length: 84
	}

	[Nullable(2)]
	public RetryPolicy RetryPolicy
	{
		[NullableContext(2)]
		 get { } //Length: 84
		[NullableContext(2)]
		 set { } //Length: 92
	}

	public MethodConfig() { }

	internal MethodConfig(IDictionary<String, Object> inner) { }

	[NullableContext(2)]
	public HedgingPolicy get_HedgingPolicy() { }

	public IList<MethodName> get_Names() { }

	[NullableContext(2)]
	public RetryPolicy get_RetryPolicy() { }

	[NullableContext(2)]
	public void set_RetryPolicy(RetryPolicy value) { }

}

