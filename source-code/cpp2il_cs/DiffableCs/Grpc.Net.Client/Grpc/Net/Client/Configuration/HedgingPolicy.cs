namespace Grpc.Net.Client.Configuration;

[Nullable(0)]
[NullableContext(1)]
public sealed class HedgingPolicy : ConfigObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<StatusCode, Object> <>9__5_1; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, StatusCode> <>9__5_2; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1, 2, 1})]
		public static Func<IList`1<Object>, Values`2<StatusCode, Object>> <>9__5_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal Values<StatusCode, Object> <.ctor>b__5_0(IList<Object> i) { }

		internal object <.ctor>b__5_1(StatusCode s) { }

		internal StatusCode <.ctor>b__5_2(object s) { }

	}

	private readonly ConfigProperty<Values`2<StatusCode, Object>, IList`1<Object>> _nonFatalStatusCodes; //Field offset: 0x18

	public Nullable<TimeSpan> HedgingDelay
	{
		 get { } //Length: 108
	}

	public Nullable<Int32> MaxAttempts
	{
		 get { } //Length: 160
	}

	public IList<StatusCode> NonFatalStatusCodes
	{
		 get { } //Length: 84
	}

	internal HedgingPolicy(IDictionary<String, Object> inner) { }

	public Nullable<TimeSpan> get_HedgingDelay() { }

	public Nullable<Int32> get_MaxAttempts() { }

	public IList<StatusCode> get_NonFatalStatusCodes() { }

}

