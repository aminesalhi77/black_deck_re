namespace Grpc.Net.Client.Configuration;

[Nullable(0)]
[NullableContext(1)]
public sealed class RetryPolicy : ConfigObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<StatusCode, Object> <>9__6_1; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, StatusCode> <>9__6_2; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 2, 1})]
		public static Func<IList`1<Object>, Values`2<StatusCode, Object>> <>9__6_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<StatusCode, Object> <>9__7_1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, StatusCode> <>9__7_2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 2, 1})]
		public static Func<IList`1<Object>, Values`2<StatusCode, Object>> <>9__7_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal Values<StatusCode, Object> <.ctor>b__6_0(IList<Object> i) { }

		internal object <.ctor>b__6_1(StatusCode s) { }

		internal StatusCode <.ctor>b__6_2(object s) { }

		internal Values<StatusCode, Object> <.ctor>b__7_0(IList<Object> i) { }

		internal object <.ctor>b__7_1(StatusCode s) { }

		internal StatusCode <.ctor>b__7_2(object s) { }

	}

	private ConfigProperty<Values`2<StatusCode, Object>, IList`1<Object>> _retryableStatusCodes; //Field offset: 0x18

	public Nullable<Double> BackoffMultiplier
	{
		 get { } //Length: 156
		 set { } //Length: 128
	}

	public Nullable<TimeSpan> InitialBackoff
	{
		 get { } //Length: 108
		 set { } //Length: 136
	}

	public Nullable<Int32> MaxAttempts
	{
		 get { } //Length: 160
		 set { } //Length: 112
	}

	public Nullable<TimeSpan> MaxBackoff
	{
		 get { } //Length: 108
		 set { } //Length: 136
	}

	public IList<StatusCode> RetryableStatusCodes
	{
		 get { } //Length: 84
	}

	public RetryPolicy() { }

	internal RetryPolicy(IDictionary<String, Object> inner) { }

	public Nullable<Double> get_BackoffMultiplier() { }

	public Nullable<TimeSpan> get_InitialBackoff() { }

	public Nullable<Int32> get_MaxAttempts() { }

	public Nullable<TimeSpan> get_MaxBackoff() { }

	public IList<StatusCode> get_RetryableStatusCodes() { }

	public void set_BackoffMultiplier(Nullable<Double> value) { }

	public void set_InitialBackoff(Nullable<TimeSpan> value) { }

	public void set_MaxAttempts(Nullable<Int32> value) { }

	public void set_MaxBackoff(Nullable<TimeSpan> value) { }

}

