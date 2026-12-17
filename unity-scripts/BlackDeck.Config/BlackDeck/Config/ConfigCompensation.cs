using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigCompensation : IConfigCompensation
{
	[SerializeField]
	private string letterId;

	[SerializeField]
	private SerializableDateTimeUtc startDate;

	[SerializeField]
	private SerializableDateTimeUtc endDate;

	[SerializeField]
	private ConfigCompensationGlobal globalCompensation;

	[SerializeField]
	private List<ConfigCompensationCard> cardCompensations;

	[SerializeField]
	private List<ConfigCompensationSetBonus> setBonusCompensations;

	[SerializeField]
	private List<ConfigCompensationArtifact> artifactCompensations;

	public string LetterId => null;

	public DateTime? StartDate => null;

	public DateTime? EndDate => null;

	public IConfigCompensationGlobal GlobalCompensation => null;

	public IReadOnlyList<IConfigCompensationCard> CardCompensations => null;

	public IReadOnlyList<IConfigCompensationSetBonus> SetBonusCompensations => null;

	public IReadOnlyList<IConfigCompensationArtifact> ArtifactCompensations => null;
}
