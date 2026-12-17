using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class ChatMessagePanel : BaseElement
{
	[SerializeField]
	private SimpleMessagePanel simpleMessagePanel_1;

	[SerializeField]
	private SimpleMessagePanel simpleMessagePanel_2;

	private IFeatureTransitionTooltips _featureTransitionTooltips;

	private IFeatureGuildChat _featureGuildChat;

	private const float CHANGE_MESSAGE_DURATION = 1.2f;

	private IBaseChatMessage? _lastMessage;

	private Tween? _tween;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void ResetAnim()
	{
	}

	private void OnMessageChangedHandler()
	{
	}

	private void PlayChangeMessageAnim()
	{
	}

	private void PlayChangeMessageAnimComplete()
	{
	}

	public void OpenGuildChatOnClick()
	{
	}
}
