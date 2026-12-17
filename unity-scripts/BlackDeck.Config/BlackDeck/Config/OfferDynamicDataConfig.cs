using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class OfferDynamicDataConfig
{
	[SerializeField]
	[FromCsv("Offer ID Prefix")]
	private string id;

	[FromCsv("Instance")]
	[SerializeField]
	private string instance;

	[FromCsv("Priority")]
	[SerializeField]
	private string priority;

	[FromCsv("StartTime")]
	[SerializeField]
	private string startTime;

	[FromCsv("EndTime")]
	[SerializeField]
	private string endTime;

	public string ID => null;

	public string Instance => null;

	public string Priority => null;

	public string StartTime => null;

	public string EndTime => null;
}
