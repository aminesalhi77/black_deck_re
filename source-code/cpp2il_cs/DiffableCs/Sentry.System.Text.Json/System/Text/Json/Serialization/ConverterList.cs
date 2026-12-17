namespace System.Text.Json.Serialization;

[DefaultMember("Item")]
internal sealed class ConverterList : IList<JsonConverter>, ICollection<JsonConverter>, IEnumerable<JsonConverter>, IEnumerable
{
	private readonly List<JsonConverter> _list; //Field offset: 0x10
	private readonly JsonSerializerOptions _options; //Field offset: 0x18

	public override int Count
	{
		 get { } //Length: 72
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public override JsonConverter Item
	{
		 get { } //Length: 88
		 set { } //Length: 196
	}

	public ConverterList(JsonSerializerOptions options) { }

	public override void Add(JsonConverter item) { }

	public override void Clear() { }

	public override bool Contains(JsonConverter item) { }

	public override void CopyTo(JsonConverter[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override JsonConverter get_Item(int index) { }

	public override IEnumerator<JsonConverter> GetEnumerator() { }

	public override int IndexOf(JsonConverter item) { }

	public override void Insert(int index, JsonConverter item) { }

	public override bool Remove(JsonConverter item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, JsonConverter value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

