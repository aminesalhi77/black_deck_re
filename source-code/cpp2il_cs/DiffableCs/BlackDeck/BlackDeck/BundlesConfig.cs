namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class BundlesConfig
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public int abGroup; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <GetBundle>b__0(Bundle o) { }

	}

	[JsonIgnore]
	[Nullable(2)]
	public Version version; //Field offset: 0x10
	[JsonProperty("bundles")]
	[SerializeField]
	private List<Bundle> bundles; //Field offset: 0x18

	[JsonProperty("version")]
	private string SerializeVersionField
	{
		private get { } //Length: 128
		private set { } //Length: 112
	}

	public BundlesConfig() { }

	private string get_SerializeVersionField() { }

	public Bundle GetBundle(int abGroup) { }

	private void set_SerializeVersionField(string value) { }

}

