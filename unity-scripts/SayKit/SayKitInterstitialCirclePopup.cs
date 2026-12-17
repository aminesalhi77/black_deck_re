using System;
using UnityEngine;
using UnityEngine.UI;

public class SayKitInterstitialCirclePopup : MonoBehaviour
{
	private static SayKitInterstitialCirclePopup _instance;

	[SerializeField]
	private Text timerText;

	[SerializeField]
	private Image progressBar;

	private static string _place;

	private float _remainingTime;

	public bool isShowing;

	private bool _isPaused;

	private bool _shouldSkipUpdate;

	private float _duration;

	private Action _interstitialCloseCallback;

	public static SayKitInterstitialCirclePopup GetInstance()
	{
		return null;
	}

	private void Update()
	{
	}

	public void ShowPopup(string place, Action onInterstitialClosed, int countdown)
	{
	}

	private void InternalShow(int countdown)
	{
	}

	private void HidePopUp(string eventName, bool force, string rewardPlace = "")
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}
}
