using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class RankLock : IRankLock
{
	[SerializeField]
	private ConfigEnums.LockFeature lockFeature;

	[SerializeField]
	private int rank;

	[SerializeField]
	private int stage;

	[SerializeField]
	private int visibleRank;

	[SerializeField]
	private int visibleStage;

	[SerializeField]
	private bool isShowWindow;

	[SerializeField]
	private bool isShowAtRankUpWindow;

	[SerializeField]
	private bool isCheckBanned;

	[SerializeField]
	private string image;

	[SerializeField]
	private string label;

	[SerializeField]
	private string description;

	[SerializeField]
	private string popUpTag;

	public ConfigEnums.LockFeature LockFeature => ConfigEnums.LockFeature.None;

	public LockMode Mode { get; set; }

	public int Rank => 0;

	public int Stage => 0;

	public int VisibleRank => 0;

	public int VisibleStage => 0;

	public bool IsShowWindow => false;

	public bool IsShowAtRankUpWindow => false;

	public bool IsCheckBanned => false;

	public string Image => null;

	public string Label => null;

	public string Description => null;

	public string PopUpTag => null;
}
