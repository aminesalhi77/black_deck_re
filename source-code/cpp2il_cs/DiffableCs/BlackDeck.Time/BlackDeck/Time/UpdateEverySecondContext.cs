namespace BlackDeck.Time;

[Nullable(0)]
[NullableContext(1)]
public struct UpdateEverySecondContext
{
	public IGameTime gameTime; //Field offset: 0x0
	public DateTime time; //Field offset: 0x8
	public IDataPlayer playerData; //Field offset: 0x10
	public IConfig config; //Field offset: 0x18
	public CancellationToken cancellationToken; //Field offset: 0x20

}

