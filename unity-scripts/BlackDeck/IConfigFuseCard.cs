using System;
using System.Collections.Generic;
using BlackDeck;

public interface IConfigFuseCard
{
	string Id { get; }

	string CardId { get; }

	ConfigEnums.FuseType FusionType { get; }

	string MainFusion { get; }

	int FusionLimit { get; }

	DateTime StartTime { get; }

	DateTime EndTime { get; }

	int MinActiveDay { get; }

	IReadOnlyList<IConfigFuseResources> Slots { get; }
}
