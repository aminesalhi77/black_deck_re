namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public abstract class DataFeatureBase : IDataFeature
{
	protected IDataPlayer _player; //Field offset: 0x10
	protected IDataContext _context; //Field offset: 0x18

	protected DataFeatureBase() { }

	internal override void OnInitialize(IDataContext context) { }

}

