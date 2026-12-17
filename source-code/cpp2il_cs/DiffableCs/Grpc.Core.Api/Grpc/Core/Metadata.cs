namespace Grpc.Core;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[DebuggerTypeProxy(typeof(MetadataDebugView))]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class Metadata : IList<Entry>, ICollection<Entry>, IEnumerable<Entry>, IEnumerable
{
	[Nullable(0)]
	internal class Entry
	{
		private static readonly Byte[] EmptyByteArray; //Field offset: 0x0
		private readonly string key; //Field offset: 0x10
		[Nullable(2)]
		private readonly string value; //Field offset: 0x18
		[Nullable(2)]
		private readonly Byte[] valueBytes; //Field offset: 0x20

		public bool IsBinary
		{
			 get { } //Length: 16
		}

		public string Key
		{
			 get { } //Length: 8
		}

		public string Value
		{
			 get { } //Length: 80
		}

		public Byte[] ValueBytes
		{
			 get { } //Length: 212
		}

		private static Entry() { }

		public Entry(string key, Byte[] valueBytes) { }

		public Entry(string key, string value) { }

		public bool get_IsBinary() { }

		public string get_Key() { }

		public string get_Value() { }

		public Byte[] get_ValueBytes() { }

		private static bool HasBinaryHeaderSuffix(string key) { }

		private static bool IsValidKey(string input, out bool isLowercase) { }

		internal bool KeyEqualsIgnoreCase(string key) { }

		private static string NormalizeKey(string key) { }

		public virtual string ToString() { }

	}

	[Nullable(0)]
	private sealed class MetadataDebugView
	{

	}

	public static readonly Metadata Empty; //Field offset: 0x0
	private static readonly Encoding EncodingASCII; //Field offset: 0x8
	private readonly List<Entry> entries; //Field offset: 0x10
	private bool readOnly; //Field offset: 0x18

	public override int Count
	{
		 get { } //Length: 72
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public override Entry Item
	{
		 get { } //Length: 88
		 set { } //Length: 176
	}

	private static Metadata() { }

	public Metadata() { }

	public override void Add(Entry item) { }

	public void Add(string key, string value) { }

	public void Add(string key, Byte[] valueBytes) { }

	private void CheckWriteable() { }

	public override void Clear() { }

	public override bool Contains(Entry item) { }

	public override void CopyTo(Entry[] array, int arrayIndex) { }

	internal Metadata Freeze() { }

	public Entry Get(string key) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override Entry get_Item(int index) { }

	public override IEnumerator<Entry> GetEnumerator() { }

	public string GetValue(string key) { }

	public override int IndexOf(Entry item) { }

	public override void Insert(int index, Entry item) { }

	public override bool Remove(Entry item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, Entry value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

