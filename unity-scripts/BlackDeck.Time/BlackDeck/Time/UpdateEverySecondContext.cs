using System;
using System.Threading;
using BlackDeck.Data;

namespace BlackDeck.Time;

public struct UpdateEverySecondContext
{
	public IGameTime gameTime;

	public DateTime time;

	public IDataPlayer playerData;

	public IConfig config;

	public CancellationToken cancellationToken;
}
