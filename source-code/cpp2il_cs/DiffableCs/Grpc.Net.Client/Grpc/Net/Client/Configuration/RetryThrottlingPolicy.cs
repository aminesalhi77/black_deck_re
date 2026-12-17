namespace Grpc.Net.Client.Configuration;

[Nullable(0)]
[NullableContext(1)]
public sealed class RetryThrottlingPolicy : ConfigObject
{

	public Nullable<Int32> MaxTokens
	{
		 get { } //Length: 160
	}

	public Nullable<Double> TokenRatio
	{
		 get { } //Length: 156
	}

	internal RetryThrottlingPolicy(IDictionary<String, Object> inner) { }

	public Nullable<Int32> get_MaxTokens() { }

	public Nullable<Double> get_TokenRatio() { }

}

