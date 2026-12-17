using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SimpleMessagePanel : BaseElement
{
	[SerializeField]
	private RectTransform messageRect;

	[SerializeField]
	private TMP_Text messageText;

	[SerializeField]
	private bool overrideTextAlignment;

	private IFeatureArena _featureArena;

	private const float ANIM_SPEED = 200f;

	private const string SPACE_BETWEEN_MESSAGES = "        ";

	private IBaseChatMessage? _chatMessage;

	private Tween? _tween;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	private void ResetAnim()
	{
	}

	public void SetupEmpty()
	{
	}

	public void Setup(IBaseChatMessage? chatMessage)
	{
	}

	public void TryToStartLongMessageAnim()
	{
	}

	private void PlayLongMessageAnim(string message)
	{
	}

	private string GetMessage(IBaseChatMessage chatMessage)
	{
		return null;
	}
}
