using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelProgressDungeon
{
	DateTime Start { get; }

	DateTime End { get; }

	IReadOnlyList<IDataModelProgressDungeonStage> Stages { get; }
}
