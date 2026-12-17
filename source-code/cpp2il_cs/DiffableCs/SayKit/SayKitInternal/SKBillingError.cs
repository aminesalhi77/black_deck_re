namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SKBillingError
{
	[CompilerGenerated]
	private string <Message>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SKBillingErrorType <Type>k__BackingField; //Field offset: 0x18

	[JsonProperty("message")]
	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(SKBillingErrorTypeJsonConverter))]
	[JsonProperty("type")]
	public SKBillingErrorType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public SKBillingError() { }

	public SKBillingError(string message) { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public SKBillingErrorType get_Type() { }

	[CompilerGenerated]
	public void set_Message(string value) { }

	[CompilerGenerated]
	public void set_Type(SKBillingErrorType value) { }

	public virtual string ToString() { }

}

