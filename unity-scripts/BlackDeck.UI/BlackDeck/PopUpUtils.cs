using System;
using System.Collections.Generic;
using BlackDeck.UI;
using UnityEngine;

namespace BlackDeck;

public static class PopUpUtils
{
	public const string LootOverflowToMailPopUpTag = "LootOverflowToMail";

	private static void TryBuy(ConfigEnums.PurchasedCurrency currency, int price, Action purchaseCallback, Action closeCallback, string label, string text, List<string> textAdd, string spriteName, float spriteSize, bool isLockButton = false)
	{
	}

	public static void ShowWarningLeader(ConfigEnums.DeckType deckType = ConfigEnums.DeckType.SimpleDeck, string deckId = null, IReadOnlyList<string> availableTags = null)
	{
	}

	public static void ShowWarningCardSlots(Action nextCallBack)
	{
	}

	public static void ShowWarningLootOverflowToMail(bool isCards, Action goToMailCallback)
	{
	}

	public static void ShowWarningLootOverflowCards(Action goToCardsCallback)
	{
	}

	public static void ShowWarningLootOverflowArtifacts(Action sellCallback)
	{
	}

	public static WarningPopUp ShowWarningNetworkNotReachable()
	{
		return null;
	}

	public static void ShowWarningArtifactSlots(Action nextCallBack, IDeckCard card)
	{
	}

	public static void ShowAlertDeleteAll(Action deleteAllCallback)
	{
	}

	public static void ShowWarningNotStackSetEffects(WarningPopUp.Message callback = null)
	{
	}

	public static void ShowWarningNotHeroSetEffects(WarningPopUp.Message callback = null)
	{
	}

	public static void ShowWarningSacrificeCard3Stars(WarningPopUp.Message callback = null)
	{
	}

	public static void ShowWarningSacrificeCardTrait(WarningPopUp.Message callback = null)
	{
	}

	public static void ShowWarningSacrificeCardWithEquipments(WarningPopUp.Message callback)
	{
	}

	public static void ShowWarningSacrificeCardWithFoil(WarningPopUp.Message callback, int essenceAmount)
	{
	}

	public static void ShowWarningPossibleUseCardInFuse(WarningPopUp.Message callback = null)
	{
	}

	public static void TryGoToArtifacts(IDeckCard card)
	{
	}

	public static void ShowMaxSlotsPopup()
	{
	}

	public static void TryBuySkipTickets()
	{
	}

	public static void WarningLastHeroCard()
	{
	}

	public static void WarningNeedNewVersion()
	{
	}

	public static void WarningMaxCardSacrificed(UsedState state, int maxCount)
	{
	}

	public static void WarningMaxLevelReached()
	{
	}

	public static void WarningMaxLevelReachedAndMaxEvolve()
	{
	}

	public static void OpenShop()
	{
	}

	public static void ShowCurrencyInfo(string materialName, RectTransform rect)
	{
	}

	public static void ShowInfo(ConfigEnums.ResourceType resource, RectTransform rectTransform)
	{
	}

	public static void ShowInfo(IDataModelEquipment item, RectTransform rectTransform)
	{
	}

	public static void ShowInfo(IDataModelEquipment item, IDeckCard deckCard, RectTransform rectTransform)
	{
	}

	public static void ShowSetInfo(string setId, RectTransform rectTransform)
	{
	}

	public static void ShowSetInfo(IDataModelEquipment item, RectTransform rectTransform)
	{
	}

	public static void ShowInfo(ILootPackage lootPackage, RectTransform rectTransform)
	{
	}

	public static void ShowLootPackageInfo(ILootPackage lootPackage, RectTransform rectTransform, string infoKey)
	{
	}

	public static void ShowInfo(string labelKey, string textKey, RectTransform rectTransform)
	{
	}

	public static void ShowInfoWithParam(string labelKey, string textKey, int param, RectTransform rectTransform)
	{
	}

	public static void ShowInfoCardShard(IConfigCard card, RectTransform rectTransform)
	{
	}

	public static (List<SpriteData>, List<Vector2>) GetPossibleLootSprites(IReadOnlyList<IDataModelItem> items)
	{
		return default;
	}

	public static IBaseWindow ShowArenaLeagueEndLootPopUp(LeagueReward rewards, ILootPackage lootPackage, Action claimedCallback = null)
	{
		return null;
	}

	public static IBaseWindow ShowClaimPopUp(IReadOnlyList<IDataModelItem> rewards, string title, Action claimedCallback = null)
	{
		return null;
	}

	public static void FlyLoots(IReadOnlyList<IDataModelItem> loots, Vector3 startPosition)
	{
	}

	public static void OpenDefeatPopUpHelp()
	{
	}

	private static void OpenSummonFromHelp()
	{
	}

	private static void OpenDeckFromHelp()
	{
	}

	public static void WarningPopupHero()
	{
	}

	public static void UpdateGameWindow()
	{
	}

	public static void ShowFatalBundleError(string? startBundleName, int configIdStart, int configIdCurrent)
	{
	}

	public static void ShowFatalServerRestartError()
	{
	}

	public static void ShowIapValidationError(IError error, IapTransaction transaction)
	{
	}

	public static void ShowFatalError(IError error = null, bool showSupportButton = false)
	{
	}

	public static void ShowStageServerNotAvailable()
	{
	}

	public static void ShowWarningPopUp(string warningName, WarningPopUp.WarningSprite warningSprite = WarningPopUp.WarningSprite.Default)
	{
	}

	public static void ShowPleaseWaitPopUp()
	{
	}

	public static void ShowWarningTestPopUp(string text)
	{
	}

	public static void ShowInputDomainWarningPopUp(string warningName)
	{
	}

	public static void ShowWarningGuildAutoJoinPopUp()
	{
	}

	public static void ShowAlreadyInGuildPopUp()
	{
	}

	public static void ShowDuplicateSubscriptionWarningPopUp()
	{
	}

	public static void ShowInitializationIAPError(string reason)
	{
	}

	public static void ShowNoAccountError()
	{
	}

	public static void ShowLiveOpsCheaterDetectedPopUp()
	{
	}

	public static void ShowArenaCheaterDetectedPopUp()
	{
	}

	public static void ShowGuildsCheaterDetectedPopUp()
	{
	}

	public static void WarningGooglePlayLogout(Action callback)
	{
	}

	public static void WarningAppleSignInLogout(Action callback)
	{
	}

	public static void WarningFacebookLogout(Action callback)
	{
	}

	public static void UpdateGameManual(string link)
	{
	}

	public static void WarningLeaveMiniGame(Action onClickQuite)
	{
	}

	public static void CloseWarning()
	{
	}

	public static void ShowAutoCloseWarning(RectTransform position, string locKey)
	{
	}

	public static void ShowAccountDeleteConfirmation()
	{
	}

	public static void ShowLanguageChangeConfirmation(string targetLanguage)
	{
	}

	public static void ShowCloseFlashOfferWarning(Action fullCloseCallback)
	{
	}

	public static void ShowMessage(string title, string message, bool isShowWarningIcon = true)
	{
	}

	private static void AnalyticsButtonAction(string popUpName, string popUpButtonAction)
	{
	}

	public static void ShowGuildsWarning(string tipsName, RectTransform rectTransform, params object[] args)
	{
	}

	public static void ShowGodsPreviewInfoPopup(RectTransform rect)
	{
	}

	public static void ShowInfoPopUp(string label, string body, RectTransform rect)
	{
	}

	public static void ShowAutoEquipDeckInfoPopUp(ConfigEnums.AutoEquipState state, bool isGodsDeck, RectTransform rect)
	{
	}

	public static void ShowBanned()
	{
	}

	public static void ShowMissionRewardPopUp(IReadOnlyList<IDataModelItem> rewards, string title)
	{
	}

	private static WarningPopUpControllerBTN GetSupportButton(IError error = null)
	{
		return null;
	}

	private static WarningPopUpControllerBTN GetSupportButton(string mailKey, string mailValue)
	{
		return null;
	}
}
