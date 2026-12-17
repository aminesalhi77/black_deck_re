using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class ArenaLeagueElement : PoolElement
{
	[SerializeField]
	private ArenaLeagueIcon leagueIcon;

	[SerializeField]
	private TMP_Text leagueName;

	[SerializeField]
	private TMP_Text leagueCups;

	[SerializeField]
	private GameObject fx;

	[SerializeField]
	private ArenaLeagueInfo arenaLeagueInfo;

	[SerializeField]
	private GameObject bgState;

	private IFeatureArena _featureArena;

	public string LeagueId { get; private set; }

	internal void Setup(IConfigArenaLeague leagueCfg, bool isBgState = false)
	{
	}

	public override void ResetElement()
	{
	}
}
