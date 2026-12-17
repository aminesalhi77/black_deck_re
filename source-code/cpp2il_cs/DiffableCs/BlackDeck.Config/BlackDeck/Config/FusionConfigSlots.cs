namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class FusionConfigSlots : IConfigFuseResources
{
	[SerializeField]
	internal string cardId; //Field offset: 0x10
	[SerializeField]
	internal int level; //Field offset: 0x18
	[SerializeField]
	internal int rank; //Field offset: 0x1C
	[SerializeField]
	internal int ascension; //Field offset: 0x20

	private override int IConfigFuseResources.Ascension
	{
		private get { } //Length: 8
	}

	private override string IConfigFuseResources.CardId
	{
		private get { } //Length: 8
	}

	private override int IConfigFuseResources.Level
	{
		private get { } //Length: 8
	}

	private override int IConfigFuseResources.Rank
	{
		private get { } //Length: 8
	}

	public FusionConfigSlots(string cardId, int level, int rank, int ascension) { }

	private override int IConfigFuseResources.get_Ascension() { }

	private override string IConfigFuseResources.get_CardId() { }

	private override int IConfigFuseResources.get_Level() { }

	private override int IConfigFuseResources.get_Rank() { }

}

