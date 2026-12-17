using System;
using UnityEngine;

namespace SayKitInternal;

internal class SayKitAssets : ScriptableObject
{
	private const string AssetName = "SayKitAssets";

	[SerializeField]
	private SayKitUI _sayKitUI;

	[SerializeField]
	private SayKitUI _sayKitUiLandscape;

	[SerializeField]
	private SayKitInterstitialCirclePopup _sayKitInterstitialCirclePopup;

	[SerializeField]
	private SayKitAdIdPopup _sayKitAdIdPopup;

	[NonSerialized]
	private static SayKitAssets _instance;

	public SayKitUI SayKitUI => null;

	public SayKitInterstitialCirclePopup SayKitInterstitialCirclePopup => null;

	public SayKitAdIdPopup SayKitAdIdPopupPrefab => null;

	public static SayKitAssets Instance => null;
}
