using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class AlertPanel : BaseElement
{
	[SerializeField]
	private Alert alert;

	[Space]
	[SerializeField]
	private List<AlertType> alertTypes;

	[SerializeField]
	private List<string> alertsByName;

	private bool _isListening;

	private bool _needUpdate;

	private IFeatureAlerts _featureAlerts;

	public virtual IEnumerable<AlertType> AlertTypes => null;

	public bool HasAlert => false;

	public void Setup(params string[] alerts)
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateAlert()
	{
	}

	private int GetCounter()
	{
		return 0;
	}

	private void Update()
	{
	}

	public void SetDirty()
	{
	}
}
