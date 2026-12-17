namespace SRDebugger;

[DefaultMember("Item")]
public struct EntryCode : IReadOnlyList<Int32>, IEnumerable<Int32>, IEnumerable, IReadOnlyCollection<Int32>
{
	public readonly int Digit1; //Field offset: 0x0
	public readonly int Digit2; //Field offset: 0x4
	public readonly int Digit3; //Field offset: 0x8
	public readonly int Digit4; //Field offset: 0xC

	public override int Count
	{
		 get { } //Length: 8
	}

	public override int Item
	{
		 get { } //Length: 144
	}

	public EntryCode(int digit1, int digit2, int digit3, int digit4) { }

	public override int get_Count() { }

	public override int get_Item(int index) { }

	[NullableContext(1)]
	public override IEnumerator<Int32> GetEnumerator() { }

	[NullableContext(1)]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

