using System.Collections.Generic;

namespace BlackDeck;

public interface ILevelExpList
{
	IReadOnlyList<int> Values { get; }
}
