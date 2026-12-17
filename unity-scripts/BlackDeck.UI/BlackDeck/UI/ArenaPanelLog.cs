using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

internal sealed class ArenaPanelLog : ArenaPanel
{
	[SerializeField]
	private Transform contentAttack;

	[SerializeField]
	private Transform contextDefence;

	[SerializeField]
	private TabsPanel panel;

	[SerializeField]
	[Space]
	private GameObject emptyLogAttack;

	[SerializeField]
	private GameObject emptyLogDefence;

	private readonly List<ArenaEnemyLogElement> _logsAttack;

	private readonly List<ArenaEnemyLogElement> _logsDefence;

	public override void OnOpen(ITabInfoPayload payload)
	{
	}

	public override void OnRefresh()
	{
	}

	public override void ResetElement()
	{
	}
}
