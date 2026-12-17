namespace Grpc.Net.Client.Configuration;

[Nullable(0)]
[NullableContext(1)]
public sealed class ServiceConfig : ConfigObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<MethodConfig, Object> <>9__7_3; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<Object, MethodConfig> <>9__7_4; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 2, 1, 1})]
		public static Func<IList`1<Object>, Values`2<MethodConfig, Object>> <>9__7_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<LoadBalancingConfig, Object> <>9__7_5; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<Object, LoadBalancingConfig> <>9__7_6; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 2, 1, 1})]
		public static Func<IList`1<Object>, Values`2<LoadBalancingConfig, Object>> <>9__7_1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 1, 2})]
		public static Func<IDictionary`2<String, Object>, RetryThrottlingPolicy> <>9__7_2; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal Values<MethodConfig, Object> <.ctor>b__7_0(IList<Object> i) { }

		internal Values<LoadBalancingConfig, Object> <.ctor>b__7_1(IList<Object> i) { }

		[NullableContext(2)]
		internal RetryThrottlingPolicy <.ctor>b__7_2(IDictionary<String, Object> i) { }

		internal object <.ctor>b__7_3(MethodConfig s) { }

		internal MethodConfig <.ctor>b__7_4(object s) { }

		internal object <.ctor>b__7_5(LoadBalancingConfig s) { }

		internal LoadBalancingConfig <.ctor>b__7_6(object s) { }

	}

	private ConfigProperty<Values`2<MethodConfig, Object>, IList`1<Object>> _methods; //Field offset: 0x18
	private ConfigProperty<Values`2<LoadBalancingConfig, Object>, IList`1<Object>> _loadBalancingConfigs; //Field offset: 0x20
	private ConfigProperty<RetryThrottlingPolicy, IDictionary`2<String, Object>> _retryThrottling; //Field offset: 0x28

	public IList<MethodConfig> MethodConfigs
	{
		 get { } //Length: 84
	}

	[Nullable(2)]
	public RetryThrottlingPolicy RetryThrottling
	{
		[NullableContext(2)]
		 get { } //Length: 84
	}

	public ServiceConfig() { }

	private static LoadBalancingConfig CreateLoadBalancingConfig(IDictionary<String, Object> s) { }

	public IList<MethodConfig> get_MethodConfigs() { }

	[NullableContext(2)]
	public RetryThrottlingPolicy get_RetryThrottling() { }

}

