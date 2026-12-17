using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CodexWindow : BaseWindow
{
	[SerializeField]
	private RectTransform fractionContainer;

	[SerializeField]
	private TMP_Text cardCounterText;

	[SerializeField]
	private CodexProgressPanel codexProgressPanel;

	private IFeatureCodex _featureCodex;

	private IFeatureFoil _featureFoil;

	private IFeatureCardCollection _featureCardCollection;

	private bool _isDirty;

	private readonly List<CodexFractionPanel> _items;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	private void Update()
	{
	}

	private void RefreshAll()
	{
	}

	private void RefreshFractionList()
	{
	}

	private void RefreshCardCounters()
	{
	}

	private void SetDirty()
	{
	}
}
