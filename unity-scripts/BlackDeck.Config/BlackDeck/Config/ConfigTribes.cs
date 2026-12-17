using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TribesConfig", menuName = "ScriptableObject/TribesConfig", order = 23)]
public class ConfigTribes : BaseConfig, IConfigTribes
{
	[SerializeField]
	private string localizationPrefix;

	[SerializeField]
	private ConfigTribe[] tribes;

	private ITribe[] _allTribes;

	private Dictionary<string, ITribe>? _tribeMap;

	public string LocalizationPrefix => null;

	private Dictionary<string, ITribe> TribeMap => null;

	public IReadOnlyList<ITribe> AllTribes => null;

	public bool TryGetTribe(string tag, out ITribe tribe)
	{
		tribe = null;
		return false;
	}

	public bool TryGetTribe(IEnumerable<string> tags, out ITribe tribe)
	{
		tribe = null;
		return false;
	}

	private Dictionary<string, ITribe> CreateTribeMap()
	{
		return null;
	}
}
