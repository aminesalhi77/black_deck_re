namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class UnitsBucket : IUnitsBucket
{
	[SerializeField]
	private int bucketShift; //Field offset: 0x10
	[SerializeField]
	private string cardId; //Field offset: 0x18

	public override int BucketShift
	{
		 get { } //Length: 8
	}

	public override string CardId
	{
		 get { } //Length: 8
	}

	public UnitsBucket(int bucketShift, string cardId) { }

	public override int get_BucketShift() { }

	public override string get_CardId() { }

}

