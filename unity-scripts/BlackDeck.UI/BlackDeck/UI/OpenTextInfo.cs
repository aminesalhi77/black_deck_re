using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackDeck.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
public class OpenTextInfo : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private TextMeshProUGUI _text;

	private Canvas _canvas;

	private readonly Dictionary<string, Action> _links;

	private void Awake()
	{
	}

	public void AddLinkAction(string linkId, Action action)
	{
	}

	public void RemoveLink(string linkId)
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}
}
