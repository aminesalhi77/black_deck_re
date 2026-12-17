using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace BlackDeck.UI;

[RequireComponent(typeof(RectTransform))]
public class AdBubbleTimerReduce : MonoBehaviour
{
	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private GameObject enableState;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	private RectTransform popUpRect;

	[SerializeField]
	private GameObject adTicketIcon;

	[SerializeField]
	private GameObject adIcon;

	[SerializeField]
	private UnityEvent onClick;

	private TimeSpan _reward;

	private bool _isAdTicket;

	public UnityEvent OnClick => null;

	public RectTransform RectTransform => null;

	public bool Enable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool Visible
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	public void SetReward(TimeSpan reward, bool isAdTicket)
	{
	}

	public void SetReward(string reward, bool showAdTicketIcon, bool showAdIcon)
	{
	}

	private void OnButtonClick()
	{
	}
}
