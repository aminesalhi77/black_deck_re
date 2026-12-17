namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
public sealed class Response : ISentryJsonSerializable, ICloneable<Response>, IUpdatable<Response>, IUpdatable
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> <InternalHeaders>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int64> <BodySize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private string <Cookies>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private object <Data>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<Int16> <StatusCode>k__BackingField; //Field offset: 0x38

	public Nullable<Int64> BodySize
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string Cookies
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public object Data
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public IDictionary<String, String> Headers
	{
		 get { } //Length: 132
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<String, String> InternalHeaders
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Nullable<Int16> StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Response() { }

	public override Response Clone() { }

	public static Response FromJson(JsonElement json) { }

	[CompilerGenerated]
	public Nullable<Int64> get_BodySize() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Cookies() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public object get_Data() { }

	public IDictionary<String, String> get_Headers() { }

	[CompilerGenerated]
	internal Dictionary<String, String> get_InternalHeaders() { }

	[CompilerGenerated]
	public Nullable<Int16> get_StatusCode() { }

	[CompilerGenerated]
	public void set_BodySize(Nullable<Int64> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Cookies(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Data(object value) { }

	[CompilerGenerated]
	private void set_InternalHeaders(Dictionary<String, String> value) { }

	[CompilerGenerated]
	public void set_StatusCode(Nullable<Int16> value) { }

	public override void UpdateFrom(Response source) { }

	public override void UpdateFrom(object source) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

