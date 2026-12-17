namespace PlayFab.Events;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabEvents
{
	[NullableContext(0)]
	internal sealed class PlayFabErrorEvent : MulticastDelegate
	{

		public PlayFabErrorEvent(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(PlayFabRequestCommon request, PlayFabError error, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(PlayFabRequestCommon request, PlayFabError error) { }

	}

	[NullableContext(0)]
	internal sealed class PlayFabRequestEvent : MulticastDelegate
	{

		public PlayFabRequestEvent`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TRequest request, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TRequest request) { }

	}

	[NullableContext(0)]
	internal sealed class PlayFabResultEvent : MulticastDelegate
	{

		public PlayFabResultEvent`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TResult result, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TResult result) { }

	}

	private static PlayFabEvents _instance; //Field offset: 0x0
	[CompilerGenerated]
	private PlayFabRequestEvent<AuthenticateCustomIdRequest> OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent; //Field offset: 0x10
	[CompilerGenerated]
	private PlayFabResultEvent<AuthenticateCustomIdResult> OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent; //Field offset: 0x18
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteRequest> OnAuthenticationDeleteRequestEvent; //Field offset: 0x20
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnAuthenticationDeleteResultEvent; //Field offset: 0x28
	[CompilerGenerated]
	private PlayFabRequestEvent<GetEntityTokenRequest> OnAuthenticationGetEntityTokenRequestEvent; //Field offset: 0x30
	[CompilerGenerated]
	private PlayFabResultEvent<GetEntityTokenResponse> OnAuthenticationGetEntityTokenResultEvent; //Field offset: 0x38
	[CompilerGenerated]
	private PlayFabRequestEvent<ValidateEntityTokenRequest> OnAuthenticationValidateEntityTokenRequestEvent; //Field offset: 0x40
	[CompilerGenerated]
	private PlayFabResultEvent<ValidateEntityTokenResponse> OnAuthenticationValidateEntityTokenResultEvent; //Field offset: 0x48
	[CompilerGenerated]
	private PlayFabResultEvent<LoginResult> OnLoginResultEvent; //Field offset: 0x50
	[CompilerGenerated]
	private PlayFabRequestEvent<AcceptTradeRequest> OnAcceptTradeRequestEvent; //Field offset: 0x58
	[CompilerGenerated]
	private PlayFabResultEvent<AcceptTradeResponse> OnAcceptTradeResultEvent; //Field offset: 0x60
	[CompilerGenerated]
	private PlayFabRequestEvent<AddFriendRequest> OnAddFriendRequestEvent; //Field offset: 0x68
	[CompilerGenerated]
	private PlayFabResultEvent<AddFriendResult> OnAddFriendResultEvent; //Field offset: 0x70
	[CompilerGenerated]
	private PlayFabRequestEvent<AddGenericIDRequest> OnAddGenericIDRequestEvent; //Field offset: 0x78
	[CompilerGenerated]
	private PlayFabResultEvent<AddGenericIDResult> OnAddGenericIDResultEvent; //Field offset: 0x80
	[CompilerGenerated]
	private PlayFabRequestEvent<AddOrUpdateContactEmailRequest> OnAddOrUpdateContactEmailRequestEvent; //Field offset: 0x88
	[CompilerGenerated]
	private PlayFabResultEvent<AddOrUpdateContactEmailResult> OnAddOrUpdateContactEmailResultEvent; //Field offset: 0x90
	[CompilerGenerated]
	private PlayFabRequestEvent<AddSharedGroupMembersRequest> OnAddSharedGroupMembersRequestEvent; //Field offset: 0x98
	[CompilerGenerated]
	private PlayFabResultEvent<AddSharedGroupMembersResult> OnAddSharedGroupMembersResultEvent; //Field offset: 0xA0
	[CompilerGenerated]
	private PlayFabRequestEvent<AddUsernamePasswordRequest> OnAddUsernamePasswordRequestEvent; //Field offset: 0xA8
	[CompilerGenerated]
	private PlayFabResultEvent<AddUsernamePasswordResult> OnAddUsernamePasswordResultEvent; //Field offset: 0xB0
	[CompilerGenerated]
	private PlayFabRequestEvent<AddUserVirtualCurrencyRequest> OnAddUserVirtualCurrencyRequestEvent; //Field offset: 0xB8
	[CompilerGenerated]
	private PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnAddUserVirtualCurrencyResultEvent; //Field offset: 0xC0
	[CompilerGenerated]
	private PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> OnAndroidDevicePushNotificationRegistrationRequestEvent; //Field offset: 0xC8
	[CompilerGenerated]
	private PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> OnAndroidDevicePushNotificationRegistrationResultEvent; //Field offset: 0xD0
	[CompilerGenerated]
	private PlayFabRequestEvent<AttributeInstallRequest> OnAttributeInstallRequestEvent; //Field offset: 0xD8
	[CompilerGenerated]
	private PlayFabResultEvent<AttributeInstallResult> OnAttributeInstallResultEvent; //Field offset: 0xE0
	[CompilerGenerated]
	private PlayFabRequestEvent<CancelTradeRequest> OnCancelTradeRequestEvent; //Field offset: 0xE8
	[CompilerGenerated]
	private PlayFabResultEvent<CancelTradeResponse> OnCancelTradeResultEvent; //Field offset: 0xF0
	[CompilerGenerated]
	private PlayFabRequestEvent<ConfirmPurchaseRequest> OnConfirmPurchaseRequestEvent; //Field offset: 0xF8
	[CompilerGenerated]
	private PlayFabResultEvent<ConfirmPurchaseResult> OnConfirmPurchaseResultEvent; //Field offset: 0x100
	[CompilerGenerated]
	private PlayFabRequestEvent<ConsumeItemRequest> OnConsumeItemRequestEvent; //Field offset: 0x108
	[CompilerGenerated]
	private PlayFabResultEvent<ConsumeItemResult> OnConsumeItemResultEvent; //Field offset: 0x110
	[CompilerGenerated]
	private PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> OnConsumeMicrosoftStoreEntitlementsRequestEvent; //Field offset: 0x118
	[CompilerGenerated]
	private PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> OnConsumeMicrosoftStoreEntitlementsResultEvent; //Field offset: 0x120
	[CompilerGenerated]
	private PlayFabRequestEvent<ConsumePS5EntitlementsRequest> OnConsumePS5EntitlementsRequestEvent; //Field offset: 0x128
	[CompilerGenerated]
	private PlayFabResultEvent<ConsumePS5EntitlementsResult> OnConsumePS5EntitlementsResultEvent; //Field offset: 0x130
	[CompilerGenerated]
	private PlayFabRequestEvent<ConsumePSNEntitlementsRequest> OnConsumePSNEntitlementsRequestEvent; //Field offset: 0x138
	[CompilerGenerated]
	private PlayFabResultEvent<ConsumePSNEntitlementsResult> OnConsumePSNEntitlementsResultEvent; //Field offset: 0x140
	[CompilerGenerated]
	private PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> OnConsumeXboxEntitlementsRequestEvent; //Field offset: 0x148
	[CompilerGenerated]
	private PlayFabResultEvent<ConsumeXboxEntitlementsResult> OnConsumeXboxEntitlementsResultEvent; //Field offset: 0x150
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateSharedGroupRequest> OnCreateSharedGroupRequestEvent; //Field offset: 0x158
	[CompilerGenerated]
	private PlayFabResultEvent<CreateSharedGroupResult> OnCreateSharedGroupResultEvent; //Field offset: 0x160
	[CompilerGenerated]
	private PlayFabRequestEvent<ExecuteCloudScriptRequest> OnExecuteCloudScriptRequestEvent; //Field offset: 0x168
	[CompilerGenerated]
	private PlayFabResultEvent<ExecuteCloudScriptResult> OnExecuteCloudScriptResultEvent; //Field offset: 0x170
	[CompilerGenerated]
	private PlayFabRequestEvent<GetAccountInfoRequest> OnGetAccountInfoRequestEvent; //Field offset: 0x178
	[CompilerGenerated]
	private PlayFabResultEvent<GetAccountInfoResult> OnGetAccountInfoResultEvent; //Field offset: 0x180
	[CompilerGenerated]
	private PlayFabRequestEvent<GetAdPlacementsRequest> OnGetAdPlacementsRequestEvent; //Field offset: 0x188
	[CompilerGenerated]
	private PlayFabResultEvent<GetAdPlacementsResult> OnGetAdPlacementsResultEvent; //Field offset: 0x190
	[CompilerGenerated]
	private PlayFabRequestEvent<ListUsersCharactersRequest> OnGetAllUsersCharactersRequestEvent; //Field offset: 0x198
	[CompilerGenerated]
	private PlayFabResultEvent<ListUsersCharactersResult> OnGetAllUsersCharactersResultEvent; //Field offset: 0x1A0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetCatalogItemsRequest> OnGetCatalogItemsRequestEvent; //Field offset: 0x1A8
	[CompilerGenerated]
	private PlayFabResultEvent<GetCatalogItemsResult> OnGetCatalogItemsResultEvent; //Field offset: 0x1B0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterDataRequestEvent; //Field offset: 0x1B8
	[CompilerGenerated]
	private PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterDataResultEvent; //Field offset: 0x1C0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetCharacterInventoryRequest> OnGetCharacterInventoryRequestEvent; //Field offset: 0x1C8
	[CompilerGenerated]
	private PlayFabResultEvent<GetCharacterInventoryResult> OnGetCharacterInventoryResultEvent; //Field offset: 0x1D0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetCharacterLeaderboardRequest> OnGetCharacterLeaderboardRequestEvent; //Field offset: 0x1D8
	[CompilerGenerated]
	private PlayFabResultEvent<GetCharacterLeaderboardResult> OnGetCharacterLeaderboardResultEvent; //Field offset: 0x1E0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterReadOnlyDataRequestEvent; //Field offset: 0x1E8
	[CompilerGenerated]
	private PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterReadOnlyDataResultEvent; //Field offset: 0x1F0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetCharacterStatisticsRequest> OnGetCharacterStatisticsRequestEvent; //Field offset: 0x1F8
	[CompilerGenerated]
	private PlayFabResultEvent<GetCharacterStatisticsResult> OnGetCharacterStatisticsResultEvent; //Field offset: 0x200
	[CompilerGenerated]
	private PlayFabRequestEvent<GetContentDownloadUrlRequest> OnGetContentDownloadUrlRequestEvent; //Field offset: 0x208
	[CompilerGenerated]
	private PlayFabResultEvent<GetContentDownloadUrlResult> OnGetContentDownloadUrlResultEvent; //Field offset: 0x210
	[CompilerGenerated]
	private PlayFabRequestEvent<CurrentGamesRequest> OnGetCurrentGamesRequestEvent; //Field offset: 0x218
	[CompilerGenerated]
	private PlayFabResultEvent<CurrentGamesResult> OnGetCurrentGamesResultEvent; //Field offset: 0x220
	[CompilerGenerated]
	private PlayFabRequestEvent<GetFriendLeaderboardRequest> OnGetFriendLeaderboardRequestEvent; //Field offset: 0x228
	[CompilerGenerated]
	private PlayFabResultEvent<GetLeaderboardResult> OnGetFriendLeaderboardResultEvent; //Field offset: 0x230
	[CompilerGenerated]
	private PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> OnGetFriendLeaderboardAroundPlayerRequestEvent; //Field offset: 0x238
	[CompilerGenerated]
	private PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> OnGetFriendLeaderboardAroundPlayerResultEvent; //Field offset: 0x240
	[CompilerGenerated]
	private PlayFabRequestEvent<GetFriendsListRequest> OnGetFriendsListRequestEvent; //Field offset: 0x248
	[CompilerGenerated]
	private PlayFabResultEvent<GetFriendsListResult> OnGetFriendsListResultEvent; //Field offset: 0x250
	[CompilerGenerated]
	private PlayFabRequestEvent<GameServerRegionsRequest> OnGetGameServerRegionsRequestEvent; //Field offset: 0x258
	[CompilerGenerated]
	private PlayFabResultEvent<GameServerRegionsResult> OnGetGameServerRegionsResultEvent; //Field offset: 0x260
	[CompilerGenerated]
	private PlayFabRequestEvent<GetLeaderboardRequest> OnGetLeaderboardRequestEvent; //Field offset: 0x268
	[CompilerGenerated]
	private PlayFabResultEvent<GetLeaderboardResult> OnGetLeaderboardResultEvent; //Field offset: 0x270
	[CompilerGenerated]
	private PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> OnGetLeaderboardAroundCharacterRequestEvent; //Field offset: 0x278
	[CompilerGenerated]
	private PlayFabResultEvent<GetLeaderboardAroundCharacterResult> OnGetLeaderboardAroundCharacterResultEvent; //Field offset: 0x280
	[CompilerGenerated]
	private PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> OnGetLeaderboardAroundPlayerRequestEvent; //Field offset: 0x288
	[CompilerGenerated]
	private PlayFabResultEvent<GetLeaderboardAroundPlayerResult> OnGetLeaderboardAroundPlayerResultEvent; //Field offset: 0x290
	[CompilerGenerated]
	private PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> OnGetLeaderboardForUserCharactersRequestEvent; //Field offset: 0x298
	[CompilerGenerated]
	private PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> OnGetLeaderboardForUserCharactersResultEvent; //Field offset: 0x2A0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPaymentTokenRequest> OnGetPaymentTokenRequestEvent; //Field offset: 0x2A8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPaymentTokenResult> OnGetPaymentTokenResultEvent; //Field offset: 0x2B0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> OnGetPhotonAuthenticationTokenRequestEvent; //Field offset: 0x2B8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPhotonAuthenticationTokenResult> OnGetPhotonAuthenticationTokenResultEvent; //Field offset: 0x2C0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayerCombinedInfoRequest> OnGetPlayerCombinedInfoRequestEvent; //Field offset: 0x2C8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayerCombinedInfoResult> OnGetPlayerCombinedInfoResultEvent; //Field offset: 0x2D0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayerProfileRequest> OnGetPlayerProfileRequestEvent; //Field offset: 0x2D8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayerProfileResult> OnGetPlayerProfileResultEvent; //Field offset: 0x2E0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayerSegmentsRequest> OnGetPlayerSegmentsRequestEvent; //Field offset: 0x2E8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayerSegmentsResult> OnGetPlayerSegmentsResultEvent; //Field offset: 0x2F0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayerStatisticsRequest> OnGetPlayerStatisticsRequestEvent; //Field offset: 0x2F8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayerStatisticsResult> OnGetPlayerStatisticsResultEvent; //Field offset: 0x300
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> OnGetPlayerStatisticVersionsRequestEvent; //Field offset: 0x308
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayerStatisticVersionsResult> OnGetPlayerStatisticVersionsResultEvent; //Field offset: 0x310
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayerTagsRequest> OnGetPlayerTagsRequestEvent; //Field offset: 0x318
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayerTagsResult> OnGetPlayerTagsResultEvent; //Field offset: 0x320
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayerTradesRequest> OnGetPlayerTradesRequestEvent; //Field offset: 0x328
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayerTradesResponse> OnGetPlayerTradesResultEvent; //Field offset: 0x330
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> OnGetPlayFabIDsFromFacebookIDsRequestEvent; //Field offset: 0x338
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> OnGetPlayFabIDsFromFacebookIDsResultEvent; //Field offset: 0x340
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent; //Field offset: 0x348
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent; //Field offset: 0x350
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> OnGetPlayFabIDsFromGameCenterIDsRequestEvent; //Field offset: 0x358
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> OnGetPlayFabIDsFromGameCenterIDsResultEvent; //Field offset: 0x360
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> OnGetPlayFabIDsFromGenericIDsRequestEvent; //Field offset: 0x368
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> OnGetPlayFabIDsFromGenericIDsResultEvent; //Field offset: 0x370
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> OnGetPlayFabIDsFromGoogleIDsRequestEvent; //Field offset: 0x378
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> OnGetPlayFabIDsFromGoogleIDsResultEvent; //Field offset: 0x380
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent; //Field offset: 0x388
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent; //Field offset: 0x390
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> OnGetPlayFabIDsFromKongregateIDsRequestEvent; //Field offset: 0x398
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> OnGetPlayFabIDsFromKongregateIDsResultEvent; //Field offset: 0x3A0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent; //Field offset: 0x3A8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent; //Field offset: 0x3B0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent; //Field offset: 0x3B8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent; //Field offset: 0x3C0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> OnGetPlayFabIDsFromPSNAccountIDsRequestEvent; //Field offset: 0x3C8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> OnGetPlayFabIDsFromPSNAccountIDsResultEvent; //Field offset: 0x3D0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> OnGetPlayFabIDsFromSteamIDsRequestEvent; //Field offset: 0x3D8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> OnGetPlayFabIDsFromSteamIDsResultEvent; //Field offset: 0x3E0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> OnGetPlayFabIDsFromTwitchIDsRequestEvent; //Field offset: 0x3E8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> OnGetPlayFabIDsFromTwitchIDsResultEvent; //Field offset: 0x3F0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> OnGetPlayFabIDsFromXboxLiveIDsRequestEvent; //Field offset: 0x3F8
	[CompilerGenerated]
	private PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> OnGetPlayFabIDsFromXboxLiveIDsResultEvent; //Field offset: 0x400
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPublisherDataRequest> OnGetPublisherDataRequestEvent; //Field offset: 0x408
	[CompilerGenerated]
	private PlayFabResultEvent<GetPublisherDataResult> OnGetPublisherDataResultEvent; //Field offset: 0x410
	[CompilerGenerated]
	private PlayFabRequestEvent<GetPurchaseRequest> OnGetPurchaseRequestEvent; //Field offset: 0x418
	[CompilerGenerated]
	private PlayFabResultEvent<GetPurchaseResult> OnGetPurchaseResultEvent; //Field offset: 0x420
	[CompilerGenerated]
	private PlayFabRequestEvent<GetSharedGroupDataRequest> OnGetSharedGroupDataRequestEvent; //Field offset: 0x428
	[CompilerGenerated]
	private PlayFabResultEvent<GetSharedGroupDataResult> OnGetSharedGroupDataResultEvent; //Field offset: 0x430
	[CompilerGenerated]
	private PlayFabRequestEvent<GetStoreItemsRequest> OnGetStoreItemsRequestEvent; //Field offset: 0x438
	[CompilerGenerated]
	private PlayFabResultEvent<GetStoreItemsResult> OnGetStoreItemsResultEvent; //Field offset: 0x440
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTimeRequest> OnGetTimeRequestEvent; //Field offset: 0x448
	[CompilerGenerated]
	private PlayFabResultEvent<GetTimeResult> OnGetTimeResultEvent; //Field offset: 0x450
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTitleDataRequest> OnGetTitleDataRequestEvent; //Field offset: 0x458
	[CompilerGenerated]
	private PlayFabResultEvent<GetTitleDataResult> OnGetTitleDataResultEvent; //Field offset: 0x460
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTitleNewsRequest> OnGetTitleNewsRequestEvent; //Field offset: 0x468
	[CompilerGenerated]
	private PlayFabResultEvent<GetTitleNewsResult> OnGetTitleNewsResultEvent; //Field offset: 0x470
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTitlePublicKeyRequest> OnGetTitlePublicKeyRequestEvent; //Field offset: 0x478
	[CompilerGenerated]
	private PlayFabResultEvent<GetTitlePublicKeyResult> OnGetTitlePublicKeyResultEvent; //Field offset: 0x480
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTradeStatusRequest> OnGetTradeStatusRequestEvent; //Field offset: 0x488
	[CompilerGenerated]
	private PlayFabResultEvent<GetTradeStatusResponse> OnGetTradeStatusResultEvent; //Field offset: 0x490
	[CompilerGenerated]
	private PlayFabRequestEvent<GetUserDataRequest> OnGetUserDataRequestEvent; //Field offset: 0x498
	[CompilerGenerated]
	private PlayFabResultEvent<GetUserDataResult> OnGetUserDataResultEvent; //Field offset: 0x4A0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetUserInventoryRequest> OnGetUserInventoryRequestEvent; //Field offset: 0x4A8
	[CompilerGenerated]
	private PlayFabResultEvent<GetUserInventoryResult> OnGetUserInventoryResultEvent; //Field offset: 0x4B0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherDataRequestEvent; //Field offset: 0x4B8
	[CompilerGenerated]
	private PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherDataResultEvent; //Field offset: 0x4C0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherReadOnlyDataRequestEvent; //Field offset: 0x4C8
	[CompilerGenerated]
	private PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherReadOnlyDataResultEvent; //Field offset: 0x4D0
	[CompilerGenerated]
	private PlayFabRequestEvent<GetUserDataRequest> OnGetUserReadOnlyDataRequestEvent; //Field offset: 0x4D8
	[CompilerGenerated]
	private PlayFabResultEvent<GetUserDataResult> OnGetUserReadOnlyDataResultEvent; //Field offset: 0x4E0
	[CompilerGenerated]
	private PlayFabRequestEvent<GrantCharacterToUserRequest> OnGrantCharacterToUserRequestEvent; //Field offset: 0x4E8
	[CompilerGenerated]
	private PlayFabResultEvent<GrantCharacterToUserResult> OnGrantCharacterToUserResultEvent; //Field offset: 0x4F0
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkAndroidDeviceIDRequest> OnLinkAndroidDeviceIDRequestEvent; //Field offset: 0x4F8
	[CompilerGenerated]
	private PlayFabResultEvent<LinkAndroidDeviceIDResult> OnLinkAndroidDeviceIDResultEvent; //Field offset: 0x500
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkAppleRequest> OnLinkAppleRequestEvent; //Field offset: 0x508
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnLinkAppleResultEvent; //Field offset: 0x510
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkCustomIDRequest> OnLinkCustomIDRequestEvent; //Field offset: 0x518
	[CompilerGenerated]
	private PlayFabResultEvent<LinkCustomIDResult> OnLinkCustomIDResultEvent; //Field offset: 0x520
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkFacebookAccountRequest> OnLinkFacebookAccountRequestEvent; //Field offset: 0x528
	[CompilerGenerated]
	private PlayFabResultEvent<LinkFacebookAccountResult> OnLinkFacebookAccountResultEvent; //Field offset: 0x530
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> OnLinkFacebookInstantGamesIdRequestEvent; //Field offset: 0x538
	[CompilerGenerated]
	private PlayFabResultEvent<LinkFacebookInstantGamesIdResult> OnLinkFacebookInstantGamesIdResultEvent; //Field offset: 0x540
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkGameCenterAccountRequest> OnLinkGameCenterAccountRequestEvent; //Field offset: 0x548
	[CompilerGenerated]
	private PlayFabResultEvent<LinkGameCenterAccountResult> OnLinkGameCenterAccountResultEvent; //Field offset: 0x550
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkGoogleAccountRequest> OnLinkGoogleAccountRequestEvent; //Field offset: 0x558
	[CompilerGenerated]
	private PlayFabResultEvent<LinkGoogleAccountResult> OnLinkGoogleAccountResultEvent; //Field offset: 0x560
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> OnLinkGooglePlayGamesServicesAccountRequestEvent; //Field offset: 0x568
	[CompilerGenerated]
	private PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> OnLinkGooglePlayGamesServicesAccountResultEvent; //Field offset: 0x570
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkIOSDeviceIDRequest> OnLinkIOSDeviceIDRequestEvent; //Field offset: 0x578
	[CompilerGenerated]
	private PlayFabResultEvent<LinkIOSDeviceIDResult> OnLinkIOSDeviceIDResultEvent; //Field offset: 0x580
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkKongregateAccountRequest> OnLinkKongregateRequestEvent; //Field offset: 0x588
	[CompilerGenerated]
	private PlayFabResultEvent<LinkKongregateAccountResult> OnLinkKongregateResultEvent; //Field offset: 0x590
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkNintendoServiceAccountRequest> OnLinkNintendoServiceAccountRequestEvent; //Field offset: 0x598
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnLinkNintendoServiceAccountResultEvent; //Field offset: 0x5A0
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> OnLinkNintendoSwitchDeviceIdRequestEvent; //Field offset: 0x5A8
	[CompilerGenerated]
	private PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> OnLinkNintendoSwitchDeviceIdResultEvent; //Field offset: 0x5B0
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkOpenIdConnectRequest> OnLinkOpenIdConnectRequestEvent; //Field offset: 0x5B8
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnLinkOpenIdConnectResultEvent; //Field offset: 0x5C0
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkPSNAccountRequest> OnLinkPSNAccountRequestEvent; //Field offset: 0x5C8
	[CompilerGenerated]
	private PlayFabResultEvent<LinkPSNAccountResult> OnLinkPSNAccountResultEvent; //Field offset: 0x5D0
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkSteamAccountRequest> OnLinkSteamAccountRequestEvent; //Field offset: 0x5D8
	[CompilerGenerated]
	private PlayFabResultEvent<LinkSteamAccountResult> OnLinkSteamAccountResultEvent; //Field offset: 0x5E0
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkTwitchAccountRequest> OnLinkTwitchRequestEvent; //Field offset: 0x5E8
	[CompilerGenerated]
	private PlayFabResultEvent<LinkTwitchAccountResult> OnLinkTwitchResultEvent; //Field offset: 0x5F0
	[CompilerGenerated]
	private PlayFabRequestEvent<LinkXboxAccountRequest> OnLinkXboxAccountRequestEvent; //Field offset: 0x5F8
	[CompilerGenerated]
	private PlayFabResultEvent<LinkXboxAccountResult> OnLinkXboxAccountResultEvent; //Field offset: 0x600
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> OnLoginWithAndroidDeviceIDRequestEvent; //Field offset: 0x608
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithAppleRequest> OnLoginWithAppleRequestEvent; //Field offset: 0x610
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithCustomIDRequest> OnLoginWithCustomIDRequestEvent; //Field offset: 0x618
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithEmailAddressRequest> OnLoginWithEmailAddressRequestEvent; //Field offset: 0x620
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithFacebookRequest> OnLoginWithFacebookRequestEvent; //Field offset: 0x628
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> OnLoginWithFacebookInstantGamesIdRequestEvent; //Field offset: 0x630
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithGameCenterRequest> OnLoginWithGameCenterRequestEvent; //Field offset: 0x638
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithGoogleAccountRequest> OnLoginWithGoogleAccountRequestEvent; //Field offset: 0x640
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> OnLoginWithGooglePlayGamesServicesRequestEvent; //Field offset: 0x648
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> OnLoginWithIOSDeviceIDRequestEvent; //Field offset: 0x650
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithKongregateRequest> OnLoginWithKongregateRequestEvent; //Field offset: 0x658
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> OnLoginWithNintendoServiceAccountRequestEvent; //Field offset: 0x660
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> OnLoginWithNintendoSwitchDeviceIdRequestEvent; //Field offset: 0x668
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithOpenIdConnectRequest> OnLoginWithOpenIdConnectRequestEvent; //Field offset: 0x670
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithPlayFabRequest> OnLoginWithPlayFabRequestEvent; //Field offset: 0x678
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithPSNRequest> OnLoginWithPSNRequestEvent; //Field offset: 0x680
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithSteamRequest> OnLoginWithSteamRequestEvent; //Field offset: 0x688
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithTwitchRequest> OnLoginWithTwitchRequestEvent; //Field offset: 0x690
	[CompilerGenerated]
	private PlayFabRequestEvent<LoginWithXboxRequest> OnLoginWithXboxRequestEvent; //Field offset: 0x698
	[CompilerGenerated]
	private PlayFabRequestEvent<MatchmakeRequest> OnMatchmakeRequestEvent; //Field offset: 0x6A0
	[CompilerGenerated]
	private PlayFabResultEvent<MatchmakeResult> OnMatchmakeResultEvent; //Field offset: 0x6A8
	[CompilerGenerated]
	private PlayFabRequestEvent<OpenTradeRequest> OnOpenTradeRequestEvent; //Field offset: 0x6B0
	[CompilerGenerated]
	private PlayFabResultEvent<OpenTradeResponse> OnOpenTradeResultEvent; //Field offset: 0x6B8
	[CompilerGenerated]
	private PlayFabRequestEvent<PayForPurchaseRequest> OnPayForPurchaseRequestEvent; //Field offset: 0x6C0
	[CompilerGenerated]
	private PlayFabResultEvent<PayForPurchaseResult> OnPayForPurchaseResultEvent; //Field offset: 0x6C8
	[CompilerGenerated]
	private PlayFabRequestEvent<PurchaseItemRequest> OnPurchaseItemRequestEvent; //Field offset: 0x6D0
	[CompilerGenerated]
	private PlayFabResultEvent<PurchaseItemResult> OnPurchaseItemResultEvent; //Field offset: 0x6D8
	[CompilerGenerated]
	private PlayFabRequestEvent<RedeemCouponRequest> OnRedeemCouponRequestEvent; //Field offset: 0x6E0
	[CompilerGenerated]
	private PlayFabResultEvent<RedeemCouponResult> OnRedeemCouponResultEvent; //Field offset: 0x6E8
	[CompilerGenerated]
	private PlayFabRequestEvent<RefreshPSNAuthTokenRequest> OnRefreshPSNAuthTokenRequestEvent; //Field offset: 0x6F0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnRefreshPSNAuthTokenResultEvent; //Field offset: 0x6F8
	[CompilerGenerated]
	private PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> OnRegisterForIOSPushNotificationRequestEvent; //Field offset: 0x700
	[CompilerGenerated]
	private PlayFabResultEvent<RegisterForIOSPushNotificationResult> OnRegisterForIOSPushNotificationResultEvent; //Field offset: 0x708
	[CompilerGenerated]
	private PlayFabRequestEvent<RegisterPlayFabUserRequest> OnRegisterPlayFabUserRequestEvent; //Field offset: 0x710
	[CompilerGenerated]
	private PlayFabResultEvent<RegisterPlayFabUserResult> OnRegisterPlayFabUserResultEvent; //Field offset: 0x718
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveContactEmailRequest> OnRemoveContactEmailRequestEvent; //Field offset: 0x720
	[CompilerGenerated]
	private PlayFabResultEvent<RemoveContactEmailResult> OnRemoveContactEmailResultEvent; //Field offset: 0x728
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveFriendRequest> OnRemoveFriendRequestEvent; //Field offset: 0x730
	[CompilerGenerated]
	private PlayFabResultEvent<RemoveFriendResult> OnRemoveFriendResultEvent; //Field offset: 0x738
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveGenericIDRequest> OnRemoveGenericIDRequestEvent; //Field offset: 0x740
	[CompilerGenerated]
	private PlayFabResultEvent<RemoveGenericIDResult> OnRemoveGenericIDResultEvent; //Field offset: 0x748
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveSharedGroupMembersRequest> OnRemoveSharedGroupMembersRequestEvent; //Field offset: 0x750
	[CompilerGenerated]
	private PlayFabResultEvent<RemoveSharedGroupMembersResult> OnRemoveSharedGroupMembersResultEvent; //Field offset: 0x758
	[CompilerGenerated]
	private PlayFabRequestEvent<ReportAdActivityRequest> OnReportAdActivityRequestEvent; //Field offset: 0x760
	[CompilerGenerated]
	private PlayFabResultEvent<ReportAdActivityResult> OnReportAdActivityResultEvent; //Field offset: 0x768
	[CompilerGenerated]
	private PlayFabRequestEvent<DeviceInfoRequest> OnReportDeviceInfoRequestEvent; //Field offset: 0x770
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnReportDeviceInfoResultEvent; //Field offset: 0x778
	[CompilerGenerated]
	private PlayFabRequestEvent<ReportPlayerClientRequest> OnReportPlayerRequestEvent; //Field offset: 0x780
	[CompilerGenerated]
	private PlayFabResultEvent<ReportPlayerClientResult> OnReportPlayerResultEvent; //Field offset: 0x788
	[CompilerGenerated]
	private PlayFabRequestEvent<RestoreIOSPurchasesRequest> OnRestoreIOSPurchasesRequestEvent; //Field offset: 0x790
	[CompilerGenerated]
	private PlayFabResultEvent<RestoreIOSPurchasesResult> OnRestoreIOSPurchasesResultEvent; //Field offset: 0x798
	[CompilerGenerated]
	private PlayFabRequestEvent<RewardAdActivityRequest> OnRewardAdActivityRequestEvent; //Field offset: 0x7A0
	[CompilerGenerated]
	private PlayFabResultEvent<RewardAdActivityResult> OnRewardAdActivityResultEvent; //Field offset: 0x7A8
	[CompilerGenerated]
	private PlayFabRequestEvent<SendAccountRecoveryEmailRequest> OnSendAccountRecoveryEmailRequestEvent; //Field offset: 0x7B0
	[CompilerGenerated]
	private PlayFabResultEvent<SendAccountRecoveryEmailResult> OnSendAccountRecoveryEmailResultEvent; //Field offset: 0x7B8
	[CompilerGenerated]
	private PlayFabRequestEvent<SetFriendTagsRequest> OnSetFriendTagsRequestEvent; //Field offset: 0x7C0
	[CompilerGenerated]
	private PlayFabResultEvent<SetFriendTagsResult> OnSetFriendTagsResultEvent; //Field offset: 0x7C8
	[CompilerGenerated]
	private PlayFabRequestEvent<SetPlayerSecretRequest> OnSetPlayerSecretRequestEvent; //Field offset: 0x7D0
	[CompilerGenerated]
	private PlayFabResultEvent<SetPlayerSecretResult> OnSetPlayerSecretResultEvent; //Field offset: 0x7D8
	[CompilerGenerated]
	private PlayFabRequestEvent<StartPurchaseRequest> OnStartPurchaseRequestEvent; //Field offset: 0x7E0
	[CompilerGenerated]
	private PlayFabResultEvent<StartPurchaseResult> OnStartPurchaseResultEvent; //Field offset: 0x7E8
	[CompilerGenerated]
	private PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> OnSubtractUserVirtualCurrencyRequestEvent; //Field offset: 0x7F0
	[CompilerGenerated]
	private PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnSubtractUserVirtualCurrencyResultEvent; //Field offset: 0x7F8
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> OnUnlinkAndroidDeviceIDRequestEvent; //Field offset: 0x800
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkAndroidDeviceIDResult> OnUnlinkAndroidDeviceIDResultEvent; //Field offset: 0x808
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkAppleRequest> OnUnlinkAppleRequestEvent; //Field offset: 0x810
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnUnlinkAppleResultEvent; //Field offset: 0x818
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkCustomIDRequest> OnUnlinkCustomIDRequestEvent; //Field offset: 0x820
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkCustomIDResult> OnUnlinkCustomIDResultEvent; //Field offset: 0x828
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkFacebookAccountRequest> OnUnlinkFacebookAccountRequestEvent; //Field offset: 0x830
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkFacebookAccountResult> OnUnlinkFacebookAccountResultEvent; //Field offset: 0x838
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> OnUnlinkFacebookInstantGamesIdRequestEvent; //Field offset: 0x840
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> OnUnlinkFacebookInstantGamesIdResultEvent; //Field offset: 0x848
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkGameCenterAccountRequest> OnUnlinkGameCenterAccountRequestEvent; //Field offset: 0x850
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkGameCenterAccountResult> OnUnlinkGameCenterAccountResultEvent; //Field offset: 0x858
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkGoogleAccountRequest> OnUnlinkGoogleAccountRequestEvent; //Field offset: 0x860
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkGoogleAccountResult> OnUnlinkGoogleAccountResultEvent; //Field offset: 0x868
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> OnUnlinkGooglePlayGamesServicesAccountRequestEvent; //Field offset: 0x870
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> OnUnlinkGooglePlayGamesServicesAccountResultEvent; //Field offset: 0x878
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> OnUnlinkIOSDeviceIDRequestEvent; //Field offset: 0x880
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkIOSDeviceIDResult> OnUnlinkIOSDeviceIDResultEvent; //Field offset: 0x888
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkKongregateAccountRequest> OnUnlinkKongregateRequestEvent; //Field offset: 0x890
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkKongregateAccountResult> OnUnlinkKongregateResultEvent; //Field offset: 0x898
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> OnUnlinkNintendoServiceAccountRequestEvent; //Field offset: 0x8A0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnUnlinkNintendoServiceAccountResultEvent; //Field offset: 0x8A8
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> OnUnlinkNintendoSwitchDeviceIdRequestEvent; //Field offset: 0x8B0
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> OnUnlinkNintendoSwitchDeviceIdResultEvent; //Field offset: 0x8B8
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkOpenIdConnectRequest> OnUnlinkOpenIdConnectRequestEvent; //Field offset: 0x8C0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnUnlinkOpenIdConnectResultEvent; //Field offset: 0x8C8
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkPSNAccountRequest> OnUnlinkPSNAccountRequestEvent; //Field offset: 0x8D0
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkPSNAccountResult> OnUnlinkPSNAccountResultEvent; //Field offset: 0x8D8
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkSteamAccountRequest> OnUnlinkSteamAccountRequestEvent; //Field offset: 0x8E0
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkSteamAccountResult> OnUnlinkSteamAccountResultEvent; //Field offset: 0x8E8
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkTwitchAccountRequest> OnUnlinkTwitchRequestEvent; //Field offset: 0x8F0
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkTwitchAccountResult> OnUnlinkTwitchResultEvent; //Field offset: 0x8F8
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlinkXboxAccountRequest> OnUnlinkXboxAccountRequestEvent; //Field offset: 0x900
	[CompilerGenerated]
	private PlayFabResultEvent<UnlinkXboxAccountResult> OnUnlinkXboxAccountResultEvent; //Field offset: 0x908
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlockContainerInstanceRequest> OnUnlockContainerInstanceRequestEvent; //Field offset: 0x910
	[CompilerGenerated]
	private PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerInstanceResultEvent; //Field offset: 0x918
	[CompilerGenerated]
	private PlayFabRequestEvent<UnlockContainerItemRequest> OnUnlockContainerItemRequestEvent; //Field offset: 0x920
	[CompilerGenerated]
	private PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerItemResultEvent; //Field offset: 0x928
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateAvatarUrlRequest> OnUpdateAvatarUrlRequestEvent; //Field offset: 0x930
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnUpdateAvatarUrlResultEvent; //Field offset: 0x938
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateCharacterDataRequest> OnUpdateCharacterDataRequestEvent; //Field offset: 0x940
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateCharacterDataResult> OnUpdateCharacterDataResultEvent; //Field offset: 0x948
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateCharacterStatisticsRequest> OnUpdateCharacterStatisticsRequestEvent; //Field offset: 0x950
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateCharacterStatisticsResult> OnUpdateCharacterStatisticsResultEvent; //Field offset: 0x958
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdatePlayerStatisticsRequest> OnUpdatePlayerStatisticsRequestEvent; //Field offset: 0x960
	[CompilerGenerated]
	private PlayFabResultEvent<UpdatePlayerStatisticsResult> OnUpdatePlayerStatisticsResultEvent; //Field offset: 0x968
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateSharedGroupDataRequest> OnUpdateSharedGroupDataRequestEvent; //Field offset: 0x970
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateSharedGroupDataResult> OnUpdateSharedGroupDataResultEvent; //Field offset: 0x978
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserDataRequestEvent; //Field offset: 0x980
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserDataResultEvent; //Field offset: 0x988
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserPublisherDataRequestEvent; //Field offset: 0x990
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserPublisherDataResultEvent; //Field offset: 0x998
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> OnUpdateUserTitleDisplayNameRequestEvent; //Field offset: 0x9A0
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateUserTitleDisplayNameResult> OnUpdateUserTitleDisplayNameResultEvent; //Field offset: 0x9A8
	[CompilerGenerated]
	private PlayFabRequestEvent<ValidateAmazonReceiptRequest> OnValidateAmazonIAPReceiptRequestEvent; //Field offset: 0x9B0
	[CompilerGenerated]
	private PlayFabResultEvent<ValidateAmazonReceiptResult> OnValidateAmazonIAPReceiptResultEvent; //Field offset: 0x9B8
	[CompilerGenerated]
	private PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> OnValidateGooglePlayPurchaseRequestEvent; //Field offset: 0x9C0
	[CompilerGenerated]
	private PlayFabResultEvent<ValidateGooglePlayPurchaseResult> OnValidateGooglePlayPurchaseResultEvent; //Field offset: 0x9C8
	[CompilerGenerated]
	private PlayFabRequestEvent<ValidateIOSReceiptRequest> OnValidateIOSReceiptRequestEvent; //Field offset: 0x9D0
	[CompilerGenerated]
	private PlayFabResultEvent<ValidateIOSReceiptResult> OnValidateIOSReceiptResultEvent; //Field offset: 0x9D8
	[CompilerGenerated]
	private PlayFabRequestEvent<ValidateWindowsReceiptRequest> OnValidateWindowsStoreReceiptRequestEvent; //Field offset: 0x9E0
	[CompilerGenerated]
	private PlayFabResultEvent<ValidateWindowsReceiptResult> OnValidateWindowsStoreReceiptResultEvent; //Field offset: 0x9E8
	[CompilerGenerated]
	private PlayFabRequestEvent<WriteClientCharacterEventRequest> OnWriteCharacterEventRequestEvent; //Field offset: 0x9F0
	[CompilerGenerated]
	private PlayFabResultEvent<WriteEventResponse> OnWriteCharacterEventResultEvent; //Field offset: 0x9F8
	[CompilerGenerated]
	private PlayFabRequestEvent<WriteClientPlayerEventRequest> OnWritePlayerEventRequestEvent; //Field offset: 0xA00
	[CompilerGenerated]
	private PlayFabResultEvent<WriteEventResponse> OnWritePlayerEventResultEvent; //Field offset: 0xA08
	[CompilerGenerated]
	private PlayFabRequestEvent<WriteTitleEventRequest> OnWriteTitleEventRequestEvent; //Field offset: 0xA10
	[CompilerGenerated]
	private PlayFabResultEvent<WriteEventResponse> OnWriteTitleEventResultEvent; //Field offset: 0xA18
	[CompilerGenerated]
	private PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> OnCloudScriptExecuteEntityCloudScriptRequestEvent; //Field offset: 0xA20
	[CompilerGenerated]
	private PlayFabResultEvent<ExecuteCloudScriptResult> OnCloudScriptExecuteEntityCloudScriptResultEvent; //Field offset: 0xA28
	[CompilerGenerated]
	private PlayFabRequestEvent<ExecuteFunctionRequest> OnCloudScriptExecuteFunctionRequestEvent; //Field offset: 0xA30
	[CompilerGenerated]
	private PlayFabResultEvent<ExecuteFunctionResult> OnCloudScriptExecuteFunctionResultEvent; //Field offset: 0xA38
	[CompilerGenerated]
	private PlayFabRequestEvent<GetFunctionRequest> OnCloudScriptGetFunctionRequestEvent; //Field offset: 0xA40
	[CompilerGenerated]
	private PlayFabResultEvent<GetFunctionResult> OnCloudScriptGetFunctionResultEvent; //Field offset: 0xA48
	[CompilerGenerated]
	private PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListFunctionsRequestEvent; //Field offset: 0xA50
	[CompilerGenerated]
	private PlayFabResultEvent<ListFunctionsResult> OnCloudScriptListFunctionsResultEvent; //Field offset: 0xA58
	[CompilerGenerated]
	private PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListHttpFunctionsRequestEvent; //Field offset: 0xA60
	[CompilerGenerated]
	private PlayFabResultEvent<ListHttpFunctionsResult> OnCloudScriptListHttpFunctionsResultEvent; //Field offset: 0xA68
	[CompilerGenerated]
	private PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListQueuedFunctionsRequestEvent; //Field offset: 0xA70
	[CompilerGenerated]
	private PlayFabResultEvent<ListQueuedFunctionsResult> OnCloudScriptListQueuedFunctionsResultEvent; //Field offset: 0xA78
	[CompilerGenerated]
	private PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent; //Field offset: 0xA80
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent; //Field offset: 0xA88
	[CompilerGenerated]
	private PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent; //Field offset: 0xA90
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent; //Field offset: 0xA98
	[CompilerGenerated]
	private PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent; //Field offset: 0xAA0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent; //Field offset: 0xAA8
	[CompilerGenerated]
	private PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent; //Field offset: 0xAB0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForScheduledTaskResultEvent; //Field offset: 0xAB8
	[CompilerGenerated]
	private PlayFabRequestEvent<RegisterHttpFunctionRequest> OnCloudScriptRegisterHttpFunctionRequestEvent; //Field offset: 0xAC0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterHttpFunctionResultEvent; //Field offset: 0xAC8
	[CompilerGenerated]
	private PlayFabRequestEvent<RegisterQueuedFunctionRequest> OnCloudScriptRegisterQueuedFunctionRequestEvent; //Field offset: 0xAD0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterQueuedFunctionResultEvent; //Field offset: 0xAD8
	[CompilerGenerated]
	private PlayFabRequestEvent<UnregisterFunctionRequest> OnCloudScriptUnregisterFunctionRequestEvent; //Field offset: 0xAE0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResult> OnCloudScriptUnregisterFunctionResultEvent; //Field offset: 0xAE8
	[CompilerGenerated]
	private PlayFabRequestEvent<AbortFileUploadsRequest> OnDataAbortFileUploadsRequestEvent; //Field offset: 0xAF0
	[CompilerGenerated]
	private PlayFabResultEvent<AbortFileUploadsResponse> OnDataAbortFileUploadsResultEvent; //Field offset: 0xAF8
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteFilesRequest> OnDataDeleteFilesRequestEvent; //Field offset: 0xB00
	[CompilerGenerated]
	private PlayFabResultEvent<DeleteFilesResponse> OnDataDeleteFilesResultEvent; //Field offset: 0xB08
	[CompilerGenerated]
	private PlayFabRequestEvent<FinalizeFileUploadsRequest> OnDataFinalizeFileUploadsRequestEvent; //Field offset: 0xB10
	[CompilerGenerated]
	private PlayFabResultEvent<FinalizeFileUploadsResponse> OnDataFinalizeFileUploadsResultEvent; //Field offset: 0xB18
	[CompilerGenerated]
	private PlayFabRequestEvent<GetFilesRequest> OnDataGetFilesRequestEvent; //Field offset: 0xB20
	[CompilerGenerated]
	private PlayFabResultEvent<GetFilesResponse> OnDataGetFilesResultEvent; //Field offset: 0xB28
	[CompilerGenerated]
	private PlayFabRequestEvent<GetObjectsRequest> OnDataGetObjectsRequestEvent; //Field offset: 0xB30
	[CompilerGenerated]
	private PlayFabResultEvent<GetObjectsResponse> OnDataGetObjectsResultEvent; //Field offset: 0xB38
	[CompilerGenerated]
	private PlayFabRequestEvent<InitiateFileUploadsRequest> OnDataInitiateFileUploadsRequestEvent; //Field offset: 0xB40
	[CompilerGenerated]
	private PlayFabResultEvent<InitiateFileUploadsResponse> OnDataInitiateFileUploadsResultEvent; //Field offset: 0xB48
	[CompilerGenerated]
	private PlayFabRequestEvent<SetObjectsRequest> OnDataSetObjectsRequestEvent; //Field offset: 0xB50
	[CompilerGenerated]
	private PlayFabResultEvent<SetObjectsResponse> OnDataSetObjectsResultEvent; //Field offset: 0xB58
	[CompilerGenerated]
	private PlayFabRequestEvent<AddInventoryItemsRequest> OnEconomyAddInventoryItemsRequestEvent; //Field offset: 0xB60
	[CompilerGenerated]
	private PlayFabResultEvent<AddInventoryItemsResponse> OnEconomyAddInventoryItemsResultEvent; //Field offset: 0xB68
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateDraftItemRequest> OnEconomyCreateDraftItemRequestEvent; //Field offset: 0xB70
	[CompilerGenerated]
	private PlayFabResultEvent<CreateDraftItemResponse> OnEconomyCreateDraftItemResultEvent; //Field offset: 0xB78
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateUploadUrlsRequest> OnEconomyCreateUploadUrlsRequestEvent; //Field offset: 0xB80
	[CompilerGenerated]
	private PlayFabResultEvent<CreateUploadUrlsResponse> OnEconomyCreateUploadUrlsResultEvent; //Field offset: 0xB88
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteEntityItemReviewsRequest> OnEconomyDeleteEntityItemReviewsRequestEvent; //Field offset: 0xB90
	[CompilerGenerated]
	private PlayFabResultEvent<DeleteEntityItemReviewsResponse> OnEconomyDeleteEntityItemReviewsResultEvent; //Field offset: 0xB98
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteInventoryCollectionRequest> OnEconomyDeleteInventoryCollectionRequestEvent; //Field offset: 0xBA0
	[CompilerGenerated]
	private PlayFabResultEvent<DeleteInventoryCollectionResponse> OnEconomyDeleteInventoryCollectionResultEvent; //Field offset: 0xBA8
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteInventoryItemsRequest> OnEconomyDeleteInventoryItemsRequestEvent; //Field offset: 0xBB0
	[CompilerGenerated]
	private PlayFabResultEvent<DeleteInventoryItemsResponse> OnEconomyDeleteInventoryItemsResultEvent; //Field offset: 0xBB8
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteItemRequest> OnEconomyDeleteItemRequestEvent; //Field offset: 0xBC0
	[CompilerGenerated]
	private PlayFabResultEvent<DeleteItemResponse> OnEconomyDeleteItemResultEvent; //Field offset: 0xBC8
	[CompilerGenerated]
	private PlayFabRequestEvent<ExecuteInventoryOperationsRequest> OnEconomyExecuteInventoryOperationsRequestEvent; //Field offset: 0xBD0
	[CompilerGenerated]
	private PlayFabResultEvent<ExecuteInventoryOperationsResponse> OnEconomyExecuteInventoryOperationsResultEvent; //Field offset: 0xBD8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetCatalogConfigRequest> OnEconomyGetCatalogConfigRequestEvent; //Field offset: 0xBE0
	[CompilerGenerated]
	private PlayFabResultEvent<GetCatalogConfigResponse> OnEconomyGetCatalogConfigResultEvent; //Field offset: 0xBE8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetDraftItemRequest> OnEconomyGetDraftItemRequestEvent; //Field offset: 0xBF0
	[CompilerGenerated]
	private PlayFabResultEvent<GetDraftItemResponse> OnEconomyGetDraftItemResultEvent; //Field offset: 0xBF8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetDraftItemsRequest> OnEconomyGetDraftItemsRequestEvent; //Field offset: 0xC00
	[CompilerGenerated]
	private PlayFabResultEvent<GetDraftItemsResponse> OnEconomyGetDraftItemsResultEvent; //Field offset: 0xC08
	[CompilerGenerated]
	private PlayFabRequestEvent<GetEntityDraftItemsRequest> OnEconomyGetEntityDraftItemsRequestEvent; //Field offset: 0xC10
	[CompilerGenerated]
	private PlayFabResultEvent<GetEntityDraftItemsResponse> OnEconomyGetEntityDraftItemsResultEvent; //Field offset: 0xC18
	[CompilerGenerated]
	private PlayFabRequestEvent<GetEntityItemReviewRequest> OnEconomyGetEntityItemReviewRequestEvent; //Field offset: 0xC20
	[CompilerGenerated]
	private PlayFabResultEvent<GetEntityItemReviewResponse> OnEconomyGetEntityItemReviewResultEvent; //Field offset: 0xC28
	[CompilerGenerated]
	private PlayFabRequestEvent<GetInventoryCollectionIdsRequest> OnEconomyGetInventoryCollectionIdsRequestEvent; //Field offset: 0xC30
	[CompilerGenerated]
	private PlayFabResultEvent<GetInventoryCollectionIdsResponse> OnEconomyGetInventoryCollectionIdsResultEvent; //Field offset: 0xC38
	[CompilerGenerated]
	private PlayFabRequestEvent<GetInventoryItemsRequest> OnEconomyGetInventoryItemsRequestEvent; //Field offset: 0xC40
	[CompilerGenerated]
	private PlayFabResultEvent<GetInventoryItemsResponse> OnEconomyGetInventoryItemsResultEvent; //Field offset: 0xC48
	[CompilerGenerated]
	private PlayFabRequestEvent<GetItemRequest> OnEconomyGetItemRequestEvent; //Field offset: 0xC50
	[CompilerGenerated]
	private PlayFabResultEvent<GetItemResponse> OnEconomyGetItemResultEvent; //Field offset: 0xC58
	[CompilerGenerated]
	private PlayFabRequestEvent<GetItemContainersRequest> OnEconomyGetItemContainersRequestEvent; //Field offset: 0xC60
	[CompilerGenerated]
	private PlayFabResultEvent<GetItemContainersResponse> OnEconomyGetItemContainersResultEvent; //Field offset: 0xC68
	[CompilerGenerated]
	private PlayFabRequestEvent<GetItemModerationStateRequest> OnEconomyGetItemModerationStateRequestEvent; //Field offset: 0xC70
	[CompilerGenerated]
	private PlayFabResultEvent<GetItemModerationStateResponse> OnEconomyGetItemModerationStateResultEvent; //Field offset: 0xC78
	[CompilerGenerated]
	private PlayFabRequestEvent<GetItemPublishStatusRequest> OnEconomyGetItemPublishStatusRequestEvent; //Field offset: 0xC80
	[CompilerGenerated]
	private PlayFabResultEvent<GetItemPublishStatusResponse> OnEconomyGetItemPublishStatusResultEvent; //Field offset: 0xC88
	[CompilerGenerated]
	private PlayFabRequestEvent<GetItemReviewsRequest> OnEconomyGetItemReviewsRequestEvent; //Field offset: 0xC90
	[CompilerGenerated]
	private PlayFabResultEvent<GetItemReviewsResponse> OnEconomyGetItemReviewsResultEvent; //Field offset: 0xC98
	[CompilerGenerated]
	private PlayFabRequestEvent<GetItemReviewSummaryRequest> OnEconomyGetItemReviewSummaryRequestEvent; //Field offset: 0xCA0
	[CompilerGenerated]
	private PlayFabResultEvent<GetItemReviewSummaryResponse> OnEconomyGetItemReviewSummaryResultEvent; //Field offset: 0xCA8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetItemsRequest> OnEconomyGetItemsRequestEvent; //Field offset: 0xCB0
	[CompilerGenerated]
	private PlayFabResultEvent<GetItemsResponse> OnEconomyGetItemsResultEvent; //Field offset: 0xCB8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetMicrosoftStoreAccessTokensRequest> OnEconomyGetMicrosoftStoreAccessTokensRequestEvent; //Field offset: 0xCC0
	[CompilerGenerated]
	private PlayFabResultEvent<GetMicrosoftStoreAccessTokensResponse> OnEconomyGetMicrosoftStoreAccessTokensResultEvent; //Field offset: 0xCC8
	[CompilerGenerated]
	private PlayFabRequestEvent<PublishDraftItemRequest> OnEconomyPublishDraftItemRequestEvent; //Field offset: 0xCD0
	[CompilerGenerated]
	private PlayFabResultEvent<PublishDraftItemResponse> OnEconomyPublishDraftItemResultEvent; //Field offset: 0xCD8
	[CompilerGenerated]
	private PlayFabRequestEvent<PurchaseInventoryItemsRequest> OnEconomyPurchaseInventoryItemsRequestEvent; //Field offset: 0xCE0
	[CompilerGenerated]
	private PlayFabResultEvent<PurchaseInventoryItemsResponse> OnEconomyPurchaseInventoryItemsResultEvent; //Field offset: 0xCE8
	[CompilerGenerated]
	private PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent; //Field offset: 0xCF0
	[CompilerGenerated]
	private PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent; //Field offset: 0xCF8
	[CompilerGenerated]
	private PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> OnEconomyRedeemGooglePlayInventoryItemsRequestEvent; //Field offset: 0xD00
	[CompilerGenerated]
	private PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> OnEconomyRedeemGooglePlayInventoryItemsResultEvent; //Field offset: 0xD08
	[CompilerGenerated]
	private PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent; //Field offset: 0xD10
	[CompilerGenerated]
	private PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent; //Field offset: 0xD18
	[CompilerGenerated]
	private PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent; //Field offset: 0xD20
	[CompilerGenerated]
	private PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> OnEconomyRedeemNintendoEShopInventoryItemsResultEvent; //Field offset: 0xD28
	[CompilerGenerated]
	private PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent; //Field offset: 0xD30
	[CompilerGenerated]
	private PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent; //Field offset: 0xD38
	[CompilerGenerated]
	private PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> OnEconomyRedeemSteamInventoryItemsRequestEvent; //Field offset: 0xD40
	[CompilerGenerated]
	private PlayFabResultEvent<RedeemSteamInventoryItemsResponse> OnEconomyRedeemSteamInventoryItemsResultEvent; //Field offset: 0xD48
	[CompilerGenerated]
	private PlayFabRequestEvent<ReportItemRequest> OnEconomyReportItemRequestEvent; //Field offset: 0xD50
	[CompilerGenerated]
	private PlayFabResultEvent<ReportItemResponse> OnEconomyReportItemResultEvent; //Field offset: 0xD58
	[CompilerGenerated]
	private PlayFabRequestEvent<ReportItemReviewRequest> OnEconomyReportItemReviewRequestEvent; //Field offset: 0xD60
	[CompilerGenerated]
	private PlayFabResultEvent<ReportItemReviewResponse> OnEconomyReportItemReviewResultEvent; //Field offset: 0xD68
	[CompilerGenerated]
	private PlayFabRequestEvent<ReviewItemRequest> OnEconomyReviewItemRequestEvent; //Field offset: 0xD70
	[CompilerGenerated]
	private PlayFabResultEvent<ReviewItemResponse> OnEconomyReviewItemResultEvent; //Field offset: 0xD78
	[CompilerGenerated]
	private PlayFabRequestEvent<SearchItemsRequest> OnEconomySearchItemsRequestEvent; //Field offset: 0xD80
	[CompilerGenerated]
	private PlayFabResultEvent<SearchItemsResponse> OnEconomySearchItemsResultEvent; //Field offset: 0xD88
	[CompilerGenerated]
	private PlayFabRequestEvent<SetItemModerationStateRequest> OnEconomySetItemModerationStateRequestEvent; //Field offset: 0xD90
	[CompilerGenerated]
	private PlayFabResultEvent<SetItemModerationStateResponse> OnEconomySetItemModerationStateResultEvent; //Field offset: 0xD98
	[CompilerGenerated]
	private PlayFabRequestEvent<SubmitItemReviewVoteRequest> OnEconomySubmitItemReviewVoteRequestEvent; //Field offset: 0xDA0
	[CompilerGenerated]
	private PlayFabResultEvent<SubmitItemReviewVoteResponse> OnEconomySubmitItemReviewVoteResultEvent; //Field offset: 0xDA8
	[CompilerGenerated]
	private PlayFabRequestEvent<SubtractInventoryItemsRequest> OnEconomySubtractInventoryItemsRequestEvent; //Field offset: 0xDB0
	[CompilerGenerated]
	private PlayFabResultEvent<SubtractInventoryItemsResponse> OnEconomySubtractInventoryItemsResultEvent; //Field offset: 0xDB8
	[CompilerGenerated]
	private PlayFabRequestEvent<TakedownItemReviewsRequest> OnEconomyTakedownItemReviewsRequestEvent; //Field offset: 0xDC0
	[CompilerGenerated]
	private PlayFabResultEvent<TakedownItemReviewsResponse> OnEconomyTakedownItemReviewsResultEvent; //Field offset: 0xDC8
	[CompilerGenerated]
	private PlayFabRequestEvent<TransferInventoryItemsRequest> OnEconomyTransferInventoryItemsRequestEvent; //Field offset: 0xDD0
	[CompilerGenerated]
	private PlayFabResultEvent<TransferInventoryItemsResponse> OnEconomyTransferInventoryItemsResultEvent; //Field offset: 0xDD8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateCatalogConfigRequest> OnEconomyUpdateCatalogConfigRequestEvent; //Field offset: 0xDE0
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateCatalogConfigResponse> OnEconomyUpdateCatalogConfigResultEvent; //Field offset: 0xDE8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateDraftItemRequest> OnEconomyUpdateDraftItemRequestEvent; //Field offset: 0xDF0
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateDraftItemResponse> OnEconomyUpdateDraftItemResultEvent; //Field offset: 0xDF8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateInventoryItemsRequest> OnEconomyUpdateInventoryItemsRequestEvent; //Field offset: 0xE00
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateInventoryItemsResponse> OnEconomyUpdateInventoryItemsResultEvent; //Field offset: 0xE08
	[CompilerGenerated]
	private PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteEventsRequestEvent; //Field offset: 0xE10
	[CompilerGenerated]
	private PlayFabResultEvent<WriteEventsResponse> OnEventsWriteEventsResultEvent; //Field offset: 0xE18
	[CompilerGenerated]
	private PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteTelemetryEventsRequestEvent; //Field offset: 0xE20
	[CompilerGenerated]
	private PlayFabResultEvent<WriteEventsResponse> OnEventsWriteTelemetryEventsResultEvent; //Field offset: 0xE28
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateExclusionGroupRequest> OnExperimentationCreateExclusionGroupRequestEvent; //Field offset: 0xE30
	[CompilerGenerated]
	private PlayFabResultEvent<CreateExclusionGroupResult> OnExperimentationCreateExclusionGroupResultEvent; //Field offset: 0xE38
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateExperimentRequest> OnExperimentationCreateExperimentRequestEvent; //Field offset: 0xE40
	[CompilerGenerated]
	private PlayFabResultEvent<CreateExperimentResult> OnExperimentationCreateExperimentResultEvent; //Field offset: 0xE48
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteExclusionGroupRequest> OnExperimentationDeleteExclusionGroupRequestEvent; //Field offset: 0xE50
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnExperimentationDeleteExclusionGroupResultEvent; //Field offset: 0xE58
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteExperimentRequest> OnExperimentationDeleteExperimentRequestEvent; //Field offset: 0xE60
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnExperimentationDeleteExperimentResultEvent; //Field offset: 0xE68
	[CompilerGenerated]
	private PlayFabRequestEvent<GetExclusionGroupsRequest> OnExperimentationGetExclusionGroupsRequestEvent; //Field offset: 0xE70
	[CompilerGenerated]
	private PlayFabResultEvent<GetExclusionGroupsResult> OnExperimentationGetExclusionGroupsResultEvent; //Field offset: 0xE78
	[CompilerGenerated]
	private PlayFabRequestEvent<GetExclusionGroupTrafficRequest> OnExperimentationGetExclusionGroupTrafficRequestEvent; //Field offset: 0xE80
	[CompilerGenerated]
	private PlayFabResultEvent<GetExclusionGroupTrafficResult> OnExperimentationGetExclusionGroupTrafficResultEvent; //Field offset: 0xE88
	[CompilerGenerated]
	private PlayFabRequestEvent<GetExperimentsRequest> OnExperimentationGetExperimentsRequestEvent; //Field offset: 0xE90
	[CompilerGenerated]
	private PlayFabResultEvent<GetExperimentsResult> OnExperimentationGetExperimentsResultEvent; //Field offset: 0xE98
	[CompilerGenerated]
	private PlayFabRequestEvent<GetLatestScorecardRequest> OnExperimentationGetLatestScorecardRequestEvent; //Field offset: 0xEA0
	[CompilerGenerated]
	private PlayFabResultEvent<GetLatestScorecardResult> OnExperimentationGetLatestScorecardResultEvent; //Field offset: 0xEA8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTreatmentAssignmentRequest> OnExperimentationGetTreatmentAssignmentRequestEvent; //Field offset: 0xEB0
	[CompilerGenerated]
	private PlayFabResultEvent<GetTreatmentAssignmentResult> OnExperimentationGetTreatmentAssignmentResultEvent; //Field offset: 0xEB8
	[CompilerGenerated]
	private PlayFabRequestEvent<StartExperimentRequest> OnExperimentationStartExperimentRequestEvent; //Field offset: 0xEC0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnExperimentationStartExperimentResultEvent; //Field offset: 0xEC8
	[CompilerGenerated]
	private PlayFabRequestEvent<StopExperimentRequest> OnExperimentationStopExperimentRequestEvent; //Field offset: 0xED0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnExperimentationStopExperimentResultEvent; //Field offset: 0xED8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateExclusionGroupRequest> OnExperimentationUpdateExclusionGroupRequestEvent; //Field offset: 0xEE0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnExperimentationUpdateExclusionGroupResultEvent; //Field offset: 0xEE8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateExperimentRequest> OnExperimentationUpdateExperimentRequestEvent; //Field offset: 0xEF0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnExperimentationUpdateExperimentResultEvent; //Field offset: 0xEF8
	[CompilerGenerated]
	private PlayFabRequestEvent<AcceptGroupApplicationRequest> OnGroupsAcceptGroupApplicationRequestEvent; //Field offset: 0xF00
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsAcceptGroupApplicationResultEvent; //Field offset: 0xF08
	[CompilerGenerated]
	private PlayFabRequestEvent<AcceptGroupInvitationRequest> OnGroupsAcceptGroupInvitationRequestEvent; //Field offset: 0xF10
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsAcceptGroupInvitationResultEvent; //Field offset: 0xF18
	[CompilerGenerated]
	private PlayFabRequestEvent<AddMembersRequest> OnGroupsAddMembersRequestEvent; //Field offset: 0xF20
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsAddMembersResultEvent; //Field offset: 0xF28
	[CompilerGenerated]
	private PlayFabRequestEvent<ApplyToGroupRequest> OnGroupsApplyToGroupRequestEvent; //Field offset: 0xF30
	[CompilerGenerated]
	private PlayFabResultEvent<ApplyToGroupResponse> OnGroupsApplyToGroupResultEvent; //Field offset: 0xF38
	[CompilerGenerated]
	private PlayFabRequestEvent<BlockEntityRequest> OnGroupsBlockEntityRequestEvent; //Field offset: 0xF40
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsBlockEntityResultEvent; //Field offset: 0xF48
	[CompilerGenerated]
	private PlayFabRequestEvent<ChangeMemberRoleRequest> OnGroupsChangeMemberRoleRequestEvent; //Field offset: 0xF50
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsChangeMemberRoleResultEvent; //Field offset: 0xF58
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateGroupRequest> OnGroupsCreateGroupRequestEvent; //Field offset: 0xF60
	[CompilerGenerated]
	private PlayFabResultEvent<CreateGroupResponse> OnGroupsCreateGroupResultEvent; //Field offset: 0xF68
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateGroupRoleRequest> OnGroupsCreateRoleRequestEvent; //Field offset: 0xF70
	[CompilerGenerated]
	private PlayFabResultEvent<CreateGroupRoleResponse> OnGroupsCreateRoleResultEvent; //Field offset: 0xF78
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteGroupRequest> OnGroupsDeleteGroupRequestEvent; //Field offset: 0xF80
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsDeleteGroupResultEvent; //Field offset: 0xF88
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteRoleRequest> OnGroupsDeleteRoleRequestEvent; //Field offset: 0xF90
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsDeleteRoleResultEvent; //Field offset: 0xF98
	[CompilerGenerated]
	private PlayFabRequestEvent<GetGroupRequest> OnGroupsGetGroupRequestEvent; //Field offset: 0xFA0
	[CompilerGenerated]
	private PlayFabResultEvent<GetGroupResponse> OnGroupsGetGroupResultEvent; //Field offset: 0xFA8
	[CompilerGenerated]
	private PlayFabRequestEvent<InviteToGroupRequest> OnGroupsInviteToGroupRequestEvent; //Field offset: 0xFB0
	[CompilerGenerated]
	private PlayFabResultEvent<InviteToGroupResponse> OnGroupsInviteToGroupResultEvent; //Field offset: 0xFB8
	[CompilerGenerated]
	private PlayFabRequestEvent<IsMemberRequest> OnGroupsIsMemberRequestEvent; //Field offset: 0xFC0
	[CompilerGenerated]
	private PlayFabResultEvent<IsMemberResponse> OnGroupsIsMemberResultEvent; //Field offset: 0xFC8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListGroupApplicationsRequest> OnGroupsListGroupApplicationsRequestEvent; //Field offset: 0xFD0
	[CompilerGenerated]
	private PlayFabResultEvent<ListGroupApplicationsResponse> OnGroupsListGroupApplicationsResultEvent; //Field offset: 0xFD8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListGroupBlocksRequest> OnGroupsListGroupBlocksRequestEvent; //Field offset: 0xFE0
	[CompilerGenerated]
	private PlayFabResultEvent<ListGroupBlocksResponse> OnGroupsListGroupBlocksResultEvent; //Field offset: 0xFE8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListGroupInvitationsRequest> OnGroupsListGroupInvitationsRequestEvent; //Field offset: 0xFF0
	[CompilerGenerated]
	private PlayFabResultEvent<ListGroupInvitationsResponse> OnGroupsListGroupInvitationsResultEvent; //Field offset: 0xFF8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListGroupMembersRequest> OnGroupsListGroupMembersRequestEvent; //Field offset: 0x1000
	[CompilerGenerated]
	private PlayFabResultEvent<ListGroupMembersResponse> OnGroupsListGroupMembersResultEvent; //Field offset: 0x1008
	[CompilerGenerated]
	private PlayFabRequestEvent<ListMembershipRequest> OnGroupsListMembershipRequestEvent; //Field offset: 0x1010
	[CompilerGenerated]
	private PlayFabResultEvent<ListMembershipResponse> OnGroupsListMembershipResultEvent; //Field offset: 0x1018
	[CompilerGenerated]
	private PlayFabRequestEvent<ListMembershipOpportunitiesRequest> OnGroupsListMembershipOpportunitiesRequestEvent; //Field offset: 0x1020
	[CompilerGenerated]
	private PlayFabResultEvent<ListMembershipOpportunitiesResponse> OnGroupsListMembershipOpportunitiesResultEvent; //Field offset: 0x1028
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveGroupApplicationRequest> OnGroupsRemoveGroupApplicationRequestEvent; //Field offset: 0x1030
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsRemoveGroupApplicationResultEvent; //Field offset: 0x1038
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveGroupInvitationRequest> OnGroupsRemoveGroupInvitationRequestEvent; //Field offset: 0x1040
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsRemoveGroupInvitationResultEvent; //Field offset: 0x1048
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveMembersRequest> OnGroupsRemoveMembersRequestEvent; //Field offset: 0x1050
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsRemoveMembersResultEvent; //Field offset: 0x1058
	[CompilerGenerated]
	private PlayFabRequestEvent<UnblockEntityRequest> OnGroupsUnblockEntityRequestEvent; //Field offset: 0x1060
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnGroupsUnblockEntityResultEvent; //Field offset: 0x1068
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateGroupRequest> OnGroupsUpdateGroupRequestEvent; //Field offset: 0x1070
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateGroupResponse> OnGroupsUpdateGroupResultEvent; //Field offset: 0x1078
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateGroupRoleRequest> OnGroupsUpdateRoleRequestEvent; //Field offset: 0x1080
	[CompilerGenerated]
	private PlayFabResultEvent<UpdateGroupRoleResponse> OnGroupsUpdateRoleResultEvent; //Field offset: 0x1088
	[CompilerGenerated]
	private PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetDetailsRequestEvent; //Field offset: 0x1090
	[CompilerGenerated]
	private PlayFabResultEvent<InsightsGetDetailsResponse> OnInsightsGetDetailsResultEvent; //Field offset: 0x1098
	[CompilerGenerated]
	private PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetLimitsRequestEvent; //Field offset: 0x10A0
	[CompilerGenerated]
	private PlayFabResultEvent<InsightsGetLimitsResponse> OnInsightsGetLimitsResultEvent; //Field offset: 0x10A8
	[CompilerGenerated]
	private PlayFabRequestEvent<InsightsGetOperationStatusRequest> OnInsightsGetOperationStatusRequestEvent; //Field offset: 0x10B0
	[CompilerGenerated]
	private PlayFabResultEvent<InsightsGetOperationStatusResponse> OnInsightsGetOperationStatusResultEvent; //Field offset: 0x10B8
	[CompilerGenerated]
	private PlayFabRequestEvent<InsightsGetPendingOperationsRequest> OnInsightsGetPendingOperationsRequestEvent; //Field offset: 0x10C0
	[CompilerGenerated]
	private PlayFabResultEvent<InsightsGetPendingOperationsResponse> OnInsightsGetPendingOperationsResultEvent; //Field offset: 0x10C8
	[CompilerGenerated]
	private PlayFabRequestEvent<InsightsSetPerformanceRequest> OnInsightsSetPerformanceRequestEvent; //Field offset: 0x10D0
	[CompilerGenerated]
	private PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetPerformanceResultEvent; //Field offset: 0x10D8
	[CompilerGenerated]
	private PlayFabRequestEvent<InsightsSetStorageRetentionRequest> OnInsightsSetStorageRetentionRequestEvent; //Field offset: 0x10E0
	[CompilerGenerated]
	private PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetStorageRetentionResultEvent; //Field offset: 0x10E8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetLanguageListRequest> OnLocalizationGetLanguageListRequestEvent; //Field offset: 0x10F0
	[CompilerGenerated]
	private PlayFabResultEvent<GetLanguageListResponse> OnLocalizationGetLanguageListResultEvent; //Field offset: 0x10F8
	[CompilerGenerated]
	private PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent; //Field offset: 0x1100
	[CompilerGenerated]
	private PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent; //Field offset: 0x1108
	[CompilerGenerated]
	private PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent; //Field offset: 0x1110
	[CompilerGenerated]
	private PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent; //Field offset: 0x1118
	[CompilerGenerated]
	private PlayFabRequestEvent<CancelMatchmakingTicketRequest> OnMultiplayerCancelMatchmakingTicketRequestEvent; //Field offset: 0x1120
	[CompilerGenerated]
	private PlayFabResultEvent<CancelMatchmakingTicketResult> OnMultiplayerCancelMatchmakingTicketResultEvent; //Field offset: 0x1128
	[CompilerGenerated]
	private PlayFabRequestEvent<CancelServerBackfillTicketRequest> OnMultiplayerCancelServerBackfillTicketRequestEvent; //Field offset: 0x1130
	[CompilerGenerated]
	private PlayFabResultEvent<CancelServerBackfillTicketResult> OnMultiplayerCancelServerBackfillTicketResultEvent; //Field offset: 0x1138
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateBuildAliasRequest> OnMultiplayerCreateBuildAliasRequestEvent; //Field offset: 0x1140
	[CompilerGenerated]
	private PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerCreateBuildAliasResultEvent; //Field offset: 0x1148
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> OnMultiplayerCreateBuildWithCustomContainerRequestEvent; //Field offset: 0x1150
	[CompilerGenerated]
	private PlayFabResultEvent<CreateBuildWithCustomContainerResponse> OnMultiplayerCreateBuildWithCustomContainerResultEvent; //Field offset: 0x1158
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> OnMultiplayerCreateBuildWithManagedContainerRequestEvent; //Field offset: 0x1160
	[CompilerGenerated]
	private PlayFabResultEvent<CreateBuildWithManagedContainerResponse> OnMultiplayerCreateBuildWithManagedContainerResultEvent; //Field offset: 0x1168
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent; //Field offset: 0x1170
	[CompilerGenerated]
	private PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> OnMultiplayerCreateBuildWithProcessBasedServerResultEvent; //Field offset: 0x1178
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateLobbyRequest> OnMultiplayerCreateLobbyRequestEvent; //Field offset: 0x1180
	[CompilerGenerated]
	private PlayFabResultEvent<CreateLobbyResult> OnMultiplayerCreateLobbyResultEvent; //Field offset: 0x1188
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateMatchmakingTicketRequest> OnMultiplayerCreateMatchmakingTicketRequestEvent; //Field offset: 0x1190
	[CompilerGenerated]
	private PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateMatchmakingTicketResultEvent; //Field offset: 0x1198
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateRemoteUserRequest> OnMultiplayerCreateRemoteUserRequestEvent; //Field offset: 0x11A0
	[CompilerGenerated]
	private PlayFabResultEvent<CreateRemoteUserResponse> OnMultiplayerCreateRemoteUserResultEvent; //Field offset: 0x11A8
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateServerBackfillTicketRequest> OnMultiplayerCreateServerBackfillTicketRequestEvent; //Field offset: 0x11B0
	[CompilerGenerated]
	private PlayFabResultEvent<CreateServerBackfillTicketResult> OnMultiplayerCreateServerBackfillTicketResultEvent; //Field offset: 0x11B8
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> OnMultiplayerCreateServerMatchmakingTicketRequestEvent; //Field offset: 0x11C0
	[CompilerGenerated]
	private PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateServerMatchmakingTicketResultEvent; //Field offset: 0x11C8
	[CompilerGenerated]
	private PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent; //Field offset: 0x11D0
	[CompilerGenerated]
	private PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent; //Field offset: 0x11D8
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteAssetRequest> OnMultiplayerDeleteAssetRequestEvent; //Field offset: 0x11E0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteAssetResultEvent; //Field offset: 0x11E8
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteBuildRequest> OnMultiplayerDeleteBuildRequestEvent; //Field offset: 0x11F0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildResultEvent; //Field offset: 0x11F8
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteBuildAliasRequest> OnMultiplayerDeleteBuildAliasRequestEvent; //Field offset: 0x1200
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildAliasResultEvent; //Field offset: 0x1208
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteBuildRegionRequest> OnMultiplayerDeleteBuildRegionRequestEvent; //Field offset: 0x1210
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildRegionResultEvent; //Field offset: 0x1218
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteCertificateRequest> OnMultiplayerDeleteCertificateRequestEvent; //Field offset: 0x1220
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteCertificateResultEvent; //Field offset: 0x1228
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteContainerImageRequest> OnMultiplayerDeleteContainerImageRepositoryRequestEvent; //Field offset: 0x1230
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteContainerImageRepositoryResultEvent; //Field offset: 0x1238
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteLobbyRequest> OnMultiplayerDeleteLobbyRequestEvent; //Field offset: 0x1240
	[CompilerGenerated]
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerDeleteLobbyResultEvent; //Field offset: 0x1248
	[CompilerGenerated]
	private PlayFabRequestEvent<DeleteRemoteUserRequest> OnMultiplayerDeleteRemoteUserRequestEvent; //Field offset: 0x1250
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteRemoteUserResultEvent; //Field offset: 0x1258
	[CompilerGenerated]
	private PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> OnMultiplayerEnableMultiplayerServersForTitleRequestEvent; //Field offset: 0x1260
	[CompilerGenerated]
	private PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> OnMultiplayerEnableMultiplayerServersForTitleResultEvent; //Field offset: 0x1268
	[CompilerGenerated]
	private PlayFabRequestEvent<FindFriendLobbiesRequest> OnMultiplayerFindFriendLobbiesRequestEvent; //Field offset: 0x1270
	[CompilerGenerated]
	private PlayFabResultEvent<FindFriendLobbiesResult> OnMultiplayerFindFriendLobbiesResultEvent; //Field offset: 0x1278
	[CompilerGenerated]
	private PlayFabRequestEvent<FindLobbiesRequest> OnMultiplayerFindLobbiesRequestEvent; //Field offset: 0x1280
	[CompilerGenerated]
	private PlayFabResultEvent<FindLobbiesResult> OnMultiplayerFindLobbiesResultEvent; //Field offset: 0x1288
	[CompilerGenerated]
	private PlayFabRequestEvent<GetAssetDownloadUrlRequest> OnMultiplayerGetAssetDownloadUrlRequestEvent; //Field offset: 0x1290
	[CompilerGenerated]
	private PlayFabResultEvent<GetAssetDownloadUrlResponse> OnMultiplayerGetAssetDownloadUrlResultEvent; //Field offset: 0x1298
	[CompilerGenerated]
	private PlayFabRequestEvent<GetAssetUploadUrlRequest> OnMultiplayerGetAssetUploadUrlRequestEvent; //Field offset: 0x12A0
	[CompilerGenerated]
	private PlayFabResultEvent<GetAssetUploadUrlResponse> OnMultiplayerGetAssetUploadUrlResultEvent; //Field offset: 0x12A8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetBuildRequest> OnMultiplayerGetBuildRequestEvent; //Field offset: 0x12B0
	[CompilerGenerated]
	private PlayFabResultEvent<GetBuildResponse> OnMultiplayerGetBuildResultEvent; //Field offset: 0x12B8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetBuildAliasRequest> OnMultiplayerGetBuildAliasRequestEvent; //Field offset: 0x12C0
	[CompilerGenerated]
	private PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerGetBuildAliasResultEvent; //Field offset: 0x12C8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> OnMultiplayerGetContainerRegistryCredentialsRequestEvent; //Field offset: 0x12D0
	[CompilerGenerated]
	private PlayFabResultEvent<GetContainerRegistryCredentialsResponse> OnMultiplayerGetContainerRegistryCredentialsResultEvent; //Field offset: 0x12D8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetLobbyRequest> OnMultiplayerGetLobbyRequestEvent; //Field offset: 0x12E0
	[CompilerGenerated]
	private PlayFabResultEvent<GetLobbyResult> OnMultiplayerGetLobbyResultEvent; //Field offset: 0x12E8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetMatchRequest> OnMultiplayerGetMatchRequestEvent; //Field offset: 0x12F0
	[CompilerGenerated]
	private PlayFabResultEvent<GetMatchResult> OnMultiplayerGetMatchResultEvent; //Field offset: 0x12F8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetMatchmakingQueueRequest> OnMultiplayerGetMatchmakingQueueRequestEvent; //Field offset: 0x1300
	[CompilerGenerated]
	private PlayFabResultEvent<GetMatchmakingQueueResult> OnMultiplayerGetMatchmakingQueueResultEvent; //Field offset: 0x1308
	[CompilerGenerated]
	private PlayFabRequestEvent<GetMatchmakingTicketRequest> OnMultiplayerGetMatchmakingTicketRequestEvent; //Field offset: 0x1310
	[CompilerGenerated]
	private PlayFabResultEvent<GetMatchmakingTicketResult> OnMultiplayerGetMatchmakingTicketResultEvent; //Field offset: 0x1318
	[CompilerGenerated]
	private PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> OnMultiplayerGetMultiplayerServerDetailsRequestEvent; //Field offset: 0x1320
	[CompilerGenerated]
	private PlayFabResultEvent<GetMultiplayerServerDetailsResponse> OnMultiplayerGetMultiplayerServerDetailsResultEvent; //Field offset: 0x1328
	[CompilerGenerated]
	private PlayFabRequestEvent<GetMultiplayerServerLogsRequest> OnMultiplayerGetMultiplayerServerLogsRequestEvent; //Field offset: 0x1330
	[CompilerGenerated]
	private PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerServerLogsResultEvent; //Field offset: 0x1338
	[CompilerGenerated]
	private PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent; //Field offset: 0x1340
	[CompilerGenerated]
	private PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent; //Field offset: 0x1348
	[CompilerGenerated]
	private PlayFabRequestEvent<GetQueueStatisticsRequest> OnMultiplayerGetQueueStatisticsRequestEvent; //Field offset: 0x1350
	[CompilerGenerated]
	private PlayFabResultEvent<GetQueueStatisticsResult> OnMultiplayerGetQueueStatisticsResultEvent; //Field offset: 0x1358
	[CompilerGenerated]
	private PlayFabRequestEvent<GetRemoteLoginEndpointRequest> OnMultiplayerGetRemoteLoginEndpointRequestEvent; //Field offset: 0x1360
	[CompilerGenerated]
	private PlayFabResultEvent<GetRemoteLoginEndpointResponse> OnMultiplayerGetRemoteLoginEndpointResultEvent; //Field offset: 0x1368
	[CompilerGenerated]
	private PlayFabRequestEvent<GetServerBackfillTicketRequest> OnMultiplayerGetServerBackfillTicketRequestEvent; //Field offset: 0x1370
	[CompilerGenerated]
	private PlayFabResultEvent<GetServerBackfillTicketResult> OnMultiplayerGetServerBackfillTicketResultEvent; //Field offset: 0x1378
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent; //Field offset: 0x1380
	[CompilerGenerated]
	private PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent; //Field offset: 0x1388
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent; //Field offset: 0x1390
	[CompilerGenerated]
	private PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent; //Field offset: 0x1398
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent; //Field offset: 0x13A0
	[CompilerGenerated]
	private PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent; //Field offset: 0x13A8
	[CompilerGenerated]
	private PlayFabRequestEvent<InviteToLobbyRequest> OnMultiplayerInviteToLobbyRequestEvent; //Field offset: 0x13B0
	[CompilerGenerated]
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerInviteToLobbyResultEvent; //Field offset: 0x13B8
	[CompilerGenerated]
	private PlayFabRequestEvent<JoinArrangedLobbyRequest> OnMultiplayerJoinArrangedLobbyRequestEvent; //Field offset: 0x13C0
	[CompilerGenerated]
	private PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinArrangedLobbyResultEvent; //Field offset: 0x13C8
	[CompilerGenerated]
	private PlayFabRequestEvent<JoinLobbyRequest> OnMultiplayerJoinLobbyRequestEvent; //Field offset: 0x13D0
	[CompilerGenerated]
	private PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinLobbyResultEvent; //Field offset: 0x13D8
	[CompilerGenerated]
	private PlayFabRequestEvent<JoinMatchmakingTicketRequest> OnMultiplayerJoinMatchmakingTicketRequestEvent; //Field offset: 0x13E0
	[CompilerGenerated]
	private PlayFabResultEvent<JoinMatchmakingTicketResult> OnMultiplayerJoinMatchmakingTicketResultEvent; //Field offset: 0x13E8
	[CompilerGenerated]
	private PlayFabRequestEvent<LeaveLobbyRequest> OnMultiplayerLeaveLobbyRequestEvent; //Field offset: 0x13F0
	[CompilerGenerated]
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerLeaveLobbyResultEvent; //Field offset: 0x13F8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListArchivedMultiplayerServersRequestEvent; //Field offset: 0x1400
	[CompilerGenerated]
	private PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListArchivedMultiplayerServersResultEvent; //Field offset: 0x1408
	[CompilerGenerated]
	private PlayFabRequestEvent<ListAssetSummariesRequest> OnMultiplayerListAssetSummariesRequestEvent; //Field offset: 0x1410
	[CompilerGenerated]
	private PlayFabResultEvent<ListAssetSummariesResponse> OnMultiplayerListAssetSummariesResultEvent; //Field offset: 0x1418
	[CompilerGenerated]
	private PlayFabRequestEvent<ListBuildAliasesRequest> OnMultiplayerListBuildAliasesRequestEvent; //Field offset: 0x1420
	[CompilerGenerated]
	private PlayFabResultEvent<ListBuildAliasesResponse> OnMultiplayerListBuildAliasesResultEvent; //Field offset: 0x1428
	[CompilerGenerated]
	private PlayFabRequestEvent<ListBuildSummariesRequest> OnMultiplayerListBuildSummariesV2RequestEvent; //Field offset: 0x1430
	[CompilerGenerated]
	private PlayFabResultEvent<ListBuildSummariesResponse> OnMultiplayerListBuildSummariesV2ResultEvent; //Field offset: 0x1438
	[CompilerGenerated]
	private PlayFabRequestEvent<ListCertificateSummariesRequest> OnMultiplayerListCertificateSummariesRequestEvent; //Field offset: 0x1440
	[CompilerGenerated]
	private PlayFabResultEvent<ListCertificateSummariesResponse> OnMultiplayerListCertificateSummariesResultEvent; //Field offset: 0x1448
	[CompilerGenerated]
	private PlayFabRequestEvent<ListContainerImagesRequest> OnMultiplayerListContainerImagesRequestEvent; //Field offset: 0x1450
	[CompilerGenerated]
	private PlayFabResultEvent<ListContainerImagesResponse> OnMultiplayerListContainerImagesResultEvent; //Field offset: 0x1458
	[CompilerGenerated]
	private PlayFabRequestEvent<ListContainerImageTagsRequest> OnMultiplayerListContainerImageTagsRequestEvent; //Field offset: 0x1460
	[CompilerGenerated]
	private PlayFabResultEvent<ListContainerImageTagsResponse> OnMultiplayerListContainerImageTagsResultEvent; //Field offset: 0x1468
	[CompilerGenerated]
	private PlayFabRequestEvent<ListMatchmakingQueuesRequest> OnMultiplayerListMatchmakingQueuesRequestEvent; //Field offset: 0x1470
	[CompilerGenerated]
	private PlayFabResultEvent<ListMatchmakingQueuesResult> OnMultiplayerListMatchmakingQueuesResultEvent; //Field offset: 0x1478
	[CompilerGenerated]
	private PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent; //Field offset: 0x1480
	[CompilerGenerated]
	private PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> OnMultiplayerListMatchmakingTicketsForPlayerResultEvent; //Field offset: 0x1488
	[CompilerGenerated]
	private PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListMultiplayerServersRequestEvent; //Field offset: 0x1490
	[CompilerGenerated]
	private PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListMultiplayerServersResultEvent; //Field offset: 0x1498
	[CompilerGenerated]
	private PlayFabRequestEvent<ListPartyQosServersRequest> OnMultiplayerListPartyQosServersRequestEvent; //Field offset: 0x14A0
	[CompilerGenerated]
	private PlayFabResultEvent<ListPartyQosServersResponse> OnMultiplayerListPartyQosServersResultEvent; //Field offset: 0x14A8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListQosServersForTitleRequest> OnMultiplayerListQosServersForTitleRequestEvent; //Field offset: 0x14B0
	[CompilerGenerated]
	private PlayFabResultEvent<ListQosServersForTitleResponse> OnMultiplayerListQosServersForTitleResultEvent; //Field offset: 0x14B8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent; //Field offset: 0x14C0
	[CompilerGenerated]
	private PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> OnMultiplayerListServerBackfillTicketsForPlayerResultEvent; //Field offset: 0x14C8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent; //Field offset: 0x14D0
	[CompilerGenerated]
	private PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent; //Field offset: 0x14D8
	[CompilerGenerated]
	private PlayFabRequestEvent<ListVirtualMachineSummariesRequest> OnMultiplayerListVirtualMachineSummariesRequestEvent; //Field offset: 0x14E0
	[CompilerGenerated]
	private PlayFabResultEvent<ListVirtualMachineSummariesResponse> OnMultiplayerListVirtualMachineSummariesResultEvent; //Field offset: 0x14E8
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveMatchmakingQueueRequest> OnMultiplayerRemoveMatchmakingQueueRequestEvent; //Field offset: 0x14F0
	[CompilerGenerated]
	private PlayFabResultEvent<RemoveMatchmakingQueueResult> OnMultiplayerRemoveMatchmakingQueueResultEvent; //Field offset: 0x14F8
	[CompilerGenerated]
	private PlayFabRequestEvent<RemoveMemberFromLobbyRequest> OnMultiplayerRemoveMemberRequestEvent; //Field offset: 0x1500
	[CompilerGenerated]
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerRemoveMemberResultEvent; //Field offset: 0x1508
	[CompilerGenerated]
	private PlayFabRequestEvent<RequestMultiplayerServerRequest> OnMultiplayerRequestMultiplayerServerRequestEvent; //Field offset: 0x1510
	[CompilerGenerated]
	private PlayFabResultEvent<RequestMultiplayerServerResponse> OnMultiplayerRequestMultiplayerServerResultEvent; //Field offset: 0x1518
	[CompilerGenerated]
	private PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent; //Field offset: 0x1520
	[CompilerGenerated]
	private PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> OnMultiplayerRolloverContainerRegistryCredentialsResultEvent; //Field offset: 0x1528
	[CompilerGenerated]
	private PlayFabRequestEvent<SetMatchmakingQueueRequest> OnMultiplayerSetMatchmakingQueueRequestEvent; //Field offset: 0x1530
	[CompilerGenerated]
	private PlayFabResultEvent<SetMatchmakingQueueResult> OnMultiplayerSetMatchmakingQueueResultEvent; //Field offset: 0x1538
	[CompilerGenerated]
	private PlayFabRequestEvent<ShutdownMultiplayerServerRequest> OnMultiplayerShutdownMultiplayerServerRequestEvent; //Field offset: 0x1540
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerShutdownMultiplayerServerResultEvent; //Field offset: 0x1548
	[CompilerGenerated]
	private PlayFabRequestEvent<SubscribeToLobbyResourceRequest> OnMultiplayerSubscribeToLobbyResourceRequestEvent; //Field offset: 0x1550
	[CompilerGenerated]
	private PlayFabResultEvent<SubscribeToLobbyResourceResult> OnMultiplayerSubscribeToLobbyResourceResultEvent; //Field offset: 0x1558
	[CompilerGenerated]
	private PlayFabRequestEvent<SubscribeToMatchResourceRequest> OnMultiplayerSubscribeToMatchmakingResourceRequestEvent; //Field offset: 0x1560
	[CompilerGenerated]
	private PlayFabResultEvent<SubscribeToMatchResourceResult> OnMultiplayerSubscribeToMatchmakingResourceResultEvent; //Field offset: 0x1568
	[CompilerGenerated]
	private PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent; //Field offset: 0x1570
	[CompilerGenerated]
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUnsubscribeFromLobbyResourceResultEvent; //Field offset: 0x1578
	[CompilerGenerated]
	private PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent; //Field offset: 0x1580
	[CompilerGenerated]
	private PlayFabResultEvent<UnsubscribeFromMatchResourceResult> OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent; //Field offset: 0x1588
	[CompilerGenerated]
	private PlayFabRequestEvent<UntagContainerImageRequest> OnMultiplayerUntagContainerImageRequestEvent; //Field offset: 0x1590
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUntagContainerImageResultEvent; //Field offset: 0x1598
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateBuildAliasRequest> OnMultiplayerUpdateBuildAliasRequestEvent; //Field offset: 0x15A0
	[CompilerGenerated]
	private PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerUpdateBuildAliasResultEvent; //Field offset: 0x15A8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateBuildNameRequest> OnMultiplayerUpdateBuildNameRequestEvent; //Field offset: 0x15B0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildNameResultEvent; //Field offset: 0x15B8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateBuildRegionRequest> OnMultiplayerUpdateBuildRegionRequestEvent; //Field offset: 0x15C0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildRegionResultEvent; //Field offset: 0x15C8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateBuildRegionsRequest> OnMultiplayerUpdateBuildRegionsRequestEvent; //Field offset: 0x15D0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildRegionsResultEvent; //Field offset: 0x15D8
	[CompilerGenerated]
	private PlayFabRequestEvent<UpdateLobbyRequest> OnMultiplayerUpdateLobbyRequestEvent; //Field offset: 0x15E0
	[CompilerGenerated]
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUpdateLobbyResultEvent; //Field offset: 0x15E8
	[CompilerGenerated]
	private PlayFabRequestEvent<UploadCertificateRequest> OnMultiplayerUploadCertificateRequestEvent; //Field offset: 0x15F0
	[CompilerGenerated]
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUploadCertificateResultEvent; //Field offset: 0x15F8
	[CompilerGenerated]
	private PlayFabRequestEvent<GetGlobalPolicyRequest> OnProfilesGetGlobalPolicyRequestEvent; //Field offset: 0x1600
	[CompilerGenerated]
	private PlayFabResultEvent<GetGlobalPolicyResponse> OnProfilesGetGlobalPolicyResultEvent; //Field offset: 0x1608
	[CompilerGenerated]
	private PlayFabRequestEvent<GetEntityProfileRequest> OnProfilesGetProfileRequestEvent; //Field offset: 0x1610
	[CompilerGenerated]
	private PlayFabResultEvent<GetEntityProfileResponse> OnProfilesGetProfileResultEvent; //Field offset: 0x1618
	[CompilerGenerated]
	private PlayFabRequestEvent<GetEntityProfilesRequest> OnProfilesGetProfilesRequestEvent; //Field offset: 0x1620
	[CompilerGenerated]
	private PlayFabResultEvent<GetEntityProfilesResponse> OnProfilesGetProfilesResultEvent; //Field offset: 0x1628
	[CompilerGenerated]
	private PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent; //Field offset: 0x1630
	[CompilerGenerated]
	private PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent; //Field offset: 0x1638
	[CompilerGenerated]
	private PlayFabRequestEvent<SetGlobalPolicyRequest> OnProfilesSetGlobalPolicyRequestEvent; //Field offset: 0x1640
	[CompilerGenerated]
	private PlayFabResultEvent<SetGlobalPolicyResponse> OnProfilesSetGlobalPolicyResultEvent; //Field offset: 0x1648
	[CompilerGenerated]
	private PlayFabRequestEvent<SetProfileLanguageRequest> OnProfilesSetProfileLanguageRequestEvent; //Field offset: 0x1650
	[CompilerGenerated]
	private PlayFabResultEvent<SetProfileLanguageResponse> OnProfilesSetProfileLanguageResultEvent; //Field offset: 0x1658
	[CompilerGenerated]
	private PlayFabRequestEvent<SetEntityProfilePolicyRequest> OnProfilesSetProfilePolicyRequestEvent; //Field offset: 0x1660
	[CompilerGenerated]
	private PlayFabResultEvent<SetEntityProfilePolicyResponse> OnProfilesSetProfilePolicyResultEvent; //Field offset: 0x1668
	[CompilerGenerated]
	private PlayFabErrorEvent OnGlobalErrorEvent; //Field offset: 0x1670

	public event PlayFabRequestEvent<AcceptTradeRequest> OnAcceptTradeRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AcceptTradeResponse> OnAcceptTradeResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddFriendRequest> OnAddFriendRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddFriendResult> OnAddFriendResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddGenericIDRequest> OnAddGenericIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddGenericIDResult> OnAddGenericIDResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddOrUpdateContactEmailRequest> OnAddOrUpdateContactEmailRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddOrUpdateContactEmailResult> OnAddOrUpdateContactEmailResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddSharedGroupMembersRequest> OnAddSharedGroupMembersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddSharedGroupMembersResult> OnAddSharedGroupMembersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddUsernamePasswordRequest> OnAddUsernamePasswordRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddUsernamePasswordResult> OnAddUsernamePasswordResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddUserVirtualCurrencyRequest> OnAddUserVirtualCurrencyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnAddUserVirtualCurrencyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> OnAndroidDevicePushNotificationRegistrationRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> OnAndroidDevicePushNotificationRegistrationResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AttributeInstallRequest> OnAttributeInstallRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AttributeInstallResult> OnAttributeInstallResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AuthenticateCustomIdRequest> OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AuthenticateCustomIdResult> OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteRequest> OnAuthenticationDeleteRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnAuthenticationDeleteResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetEntityTokenRequest> OnAuthenticationGetEntityTokenRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetEntityTokenResponse> OnAuthenticationGetEntityTokenResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ValidateEntityTokenRequest> OnAuthenticationValidateEntityTokenRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ValidateEntityTokenResponse> OnAuthenticationValidateEntityTokenResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CancelTradeRequest> OnCancelTradeRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CancelTradeResponse> OnCancelTradeResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> OnCloudScriptExecuteEntityCloudScriptRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ExecuteCloudScriptResult> OnCloudScriptExecuteEntityCloudScriptResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ExecuteFunctionRequest> OnCloudScriptExecuteFunctionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ExecuteFunctionResult> OnCloudScriptExecuteFunctionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetFunctionRequest> OnCloudScriptGetFunctionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetFunctionResult> OnCloudScriptGetFunctionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListFunctionsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListFunctionsResult> OnCloudScriptListFunctionsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListHttpFunctionsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListHttpFunctionsResult> OnCloudScriptListHttpFunctionsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListQueuedFunctionsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListQueuedFunctionsResult> OnCloudScriptListQueuedFunctionsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForScheduledTaskResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RegisterHttpFunctionRequest> OnCloudScriptRegisterHttpFunctionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterHttpFunctionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RegisterQueuedFunctionRequest> OnCloudScriptRegisterQueuedFunctionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterQueuedFunctionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnregisterFunctionRequest> OnCloudScriptUnregisterFunctionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptUnregisterFunctionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ConfirmPurchaseRequest> OnConfirmPurchaseRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ConfirmPurchaseResult> OnConfirmPurchaseResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ConsumeItemRequest> OnConsumeItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ConsumeItemResult> OnConsumeItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> OnConsumeMicrosoftStoreEntitlementsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> OnConsumeMicrosoftStoreEntitlementsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ConsumePS5EntitlementsRequest> OnConsumePS5EntitlementsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ConsumePS5EntitlementsResult> OnConsumePS5EntitlementsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ConsumePSNEntitlementsRequest> OnConsumePSNEntitlementsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ConsumePSNEntitlementsResult> OnConsumePSNEntitlementsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> OnConsumeXboxEntitlementsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ConsumeXboxEntitlementsResult> OnConsumeXboxEntitlementsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateSharedGroupRequest> OnCreateSharedGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateSharedGroupResult> OnCreateSharedGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<AbortFileUploadsRequest> OnDataAbortFileUploadsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<AbortFileUploadsResponse> OnDataAbortFileUploadsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteFilesRequest> OnDataDeleteFilesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<DeleteFilesResponse> OnDataDeleteFilesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<FinalizeFileUploadsRequest> OnDataFinalizeFileUploadsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<FinalizeFileUploadsResponse> OnDataFinalizeFileUploadsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetFilesRequest> OnDataGetFilesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetFilesResponse> OnDataGetFilesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetObjectsRequest> OnDataGetObjectsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetObjectsResponse> OnDataGetObjectsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InitiateFileUploadsRequest> OnDataInitiateFileUploadsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InitiateFileUploadsResponse> OnDataInitiateFileUploadsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetObjectsRequest> OnDataSetObjectsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetObjectsResponse> OnDataSetObjectsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<AddInventoryItemsRequest> OnEconomyAddInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<AddInventoryItemsResponse> OnEconomyAddInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateDraftItemRequest> OnEconomyCreateDraftItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateDraftItemResponse> OnEconomyCreateDraftItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateUploadUrlsRequest> OnEconomyCreateUploadUrlsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateUploadUrlsResponse> OnEconomyCreateUploadUrlsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteEntityItemReviewsRequest> OnEconomyDeleteEntityItemReviewsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<DeleteEntityItemReviewsResponse> OnEconomyDeleteEntityItemReviewsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteInventoryCollectionRequest> OnEconomyDeleteInventoryCollectionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<DeleteInventoryCollectionResponse> OnEconomyDeleteInventoryCollectionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteInventoryItemsRequest> OnEconomyDeleteInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<DeleteInventoryItemsResponse> OnEconomyDeleteInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteItemRequest> OnEconomyDeleteItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<DeleteItemResponse> OnEconomyDeleteItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ExecuteInventoryOperationsRequest> OnEconomyExecuteInventoryOperationsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ExecuteInventoryOperationsResponse> OnEconomyExecuteInventoryOperationsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetCatalogConfigRequest> OnEconomyGetCatalogConfigRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetCatalogConfigResponse> OnEconomyGetCatalogConfigResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetDraftItemRequest> OnEconomyGetDraftItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetDraftItemResponse> OnEconomyGetDraftItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetDraftItemsRequest> OnEconomyGetDraftItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetDraftItemsResponse> OnEconomyGetDraftItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetEntityDraftItemsRequest> OnEconomyGetEntityDraftItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetEntityDraftItemsResponse> OnEconomyGetEntityDraftItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetEntityItemReviewRequest> OnEconomyGetEntityItemReviewRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetEntityItemReviewResponse> OnEconomyGetEntityItemReviewResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetInventoryCollectionIdsRequest> OnEconomyGetInventoryCollectionIdsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetInventoryCollectionIdsResponse> OnEconomyGetInventoryCollectionIdsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetInventoryItemsRequest> OnEconomyGetInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetInventoryItemsResponse> OnEconomyGetInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetItemContainersRequest> OnEconomyGetItemContainersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetItemContainersResponse> OnEconomyGetItemContainersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetItemModerationStateRequest> OnEconomyGetItemModerationStateRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetItemModerationStateResponse> OnEconomyGetItemModerationStateResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetItemPublishStatusRequest> OnEconomyGetItemPublishStatusRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetItemPublishStatusResponse> OnEconomyGetItemPublishStatusResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetItemRequest> OnEconomyGetItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetItemResponse> OnEconomyGetItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetItemReviewsRequest> OnEconomyGetItemReviewsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetItemReviewsResponse> OnEconomyGetItemReviewsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetItemReviewSummaryRequest> OnEconomyGetItemReviewSummaryRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetItemReviewSummaryResponse> OnEconomyGetItemReviewSummaryResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetItemsRequest> OnEconomyGetItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetItemsResponse> OnEconomyGetItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetMicrosoftStoreAccessTokensRequest> OnEconomyGetMicrosoftStoreAccessTokensRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetMicrosoftStoreAccessTokensResponse> OnEconomyGetMicrosoftStoreAccessTokensResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<PublishDraftItemRequest> OnEconomyPublishDraftItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<PublishDraftItemResponse> OnEconomyPublishDraftItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<PurchaseInventoryItemsRequest> OnEconomyPurchaseInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<PurchaseInventoryItemsResponse> OnEconomyPurchaseInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> OnEconomyRedeemGooglePlayInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> OnEconomyRedeemGooglePlayInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> OnEconomyRedeemNintendoEShopInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> OnEconomyRedeemSteamInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RedeemSteamInventoryItemsResponse> OnEconomyRedeemSteamInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ReportItemRequest> OnEconomyReportItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ReportItemResponse> OnEconomyReportItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ReportItemReviewRequest> OnEconomyReportItemReviewRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ReportItemReviewResponse> OnEconomyReportItemReviewResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ReviewItemRequest> OnEconomyReviewItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ReviewItemResponse> OnEconomyReviewItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SearchItemsRequest> OnEconomySearchItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SearchItemsResponse> OnEconomySearchItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetItemModerationStateRequest> OnEconomySetItemModerationStateRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetItemModerationStateResponse> OnEconomySetItemModerationStateResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SubmitItemReviewVoteRequest> OnEconomySubmitItemReviewVoteRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SubmitItemReviewVoteResponse> OnEconomySubmitItemReviewVoteResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SubtractInventoryItemsRequest> OnEconomySubtractInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SubtractInventoryItemsResponse> OnEconomySubtractInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<TakedownItemReviewsRequest> OnEconomyTakedownItemReviewsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<TakedownItemReviewsResponse> OnEconomyTakedownItemReviewsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<TransferInventoryItemsRequest> OnEconomyTransferInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<TransferInventoryItemsResponse> OnEconomyTransferInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateCatalogConfigRequest> OnEconomyUpdateCatalogConfigRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateCatalogConfigResponse> OnEconomyUpdateCatalogConfigResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateDraftItemRequest> OnEconomyUpdateDraftItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateDraftItemResponse> OnEconomyUpdateDraftItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateInventoryItemsRequest> OnEconomyUpdateInventoryItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateInventoryItemsResponse> OnEconomyUpdateInventoryItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteEventsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<WriteEventsResponse> OnEventsWriteEventsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteTelemetryEventsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<WriteEventsResponse> OnEventsWriteTelemetryEventsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ExecuteCloudScriptRequest> OnExecuteCloudScriptRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ExecuteCloudScriptResult> OnExecuteCloudScriptResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateExclusionGroupRequest> OnExperimentationCreateExclusionGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateExclusionGroupResult> OnExperimentationCreateExclusionGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateExperimentRequest> OnExperimentationCreateExperimentRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateExperimentResult> OnExperimentationCreateExperimentResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteExclusionGroupRequest> OnExperimentationDeleteExclusionGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationDeleteExclusionGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteExperimentRequest> OnExperimentationDeleteExperimentRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationDeleteExperimentResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetExclusionGroupsRequest> OnExperimentationGetExclusionGroupsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetExclusionGroupsResult> OnExperimentationGetExclusionGroupsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetExclusionGroupTrafficRequest> OnExperimentationGetExclusionGroupTrafficRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetExclusionGroupTrafficResult> OnExperimentationGetExclusionGroupTrafficResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetExperimentsRequest> OnExperimentationGetExperimentsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetExperimentsResult> OnExperimentationGetExperimentsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLatestScorecardRequest> OnExperimentationGetLatestScorecardRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLatestScorecardResult> OnExperimentationGetLatestScorecardResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTreatmentAssignmentRequest> OnExperimentationGetTreatmentAssignmentRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTreatmentAssignmentResult> OnExperimentationGetTreatmentAssignmentResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<StartExperimentRequest> OnExperimentationStartExperimentRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationStartExperimentResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<StopExperimentRequest> OnExperimentationStopExperimentRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationStopExperimentResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateExclusionGroupRequest> OnExperimentationUpdateExclusionGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationUpdateExclusionGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateExperimentRequest> OnExperimentationUpdateExperimentRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationUpdateExperimentResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetAccountInfoRequest> OnGetAccountInfoRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetAccountInfoResult> OnGetAccountInfoResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetAdPlacementsRequest> OnGetAdPlacementsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetAdPlacementsResult> OnGetAdPlacementsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListUsersCharactersRequest> OnGetAllUsersCharactersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListUsersCharactersResult> OnGetAllUsersCharactersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetCatalogItemsRequest> OnGetCatalogItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetCatalogItemsResult> OnGetCatalogItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetCharacterInventoryRequest> OnGetCharacterInventoryRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetCharacterInventoryResult> OnGetCharacterInventoryResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetCharacterLeaderboardRequest> OnGetCharacterLeaderboardRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetCharacterLeaderboardResult> OnGetCharacterLeaderboardResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterReadOnlyDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterReadOnlyDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetCharacterStatisticsRequest> OnGetCharacterStatisticsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetCharacterStatisticsResult> OnGetCharacterStatisticsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetContentDownloadUrlRequest> OnGetContentDownloadUrlRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetContentDownloadUrlResult> OnGetContentDownloadUrlResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CurrentGamesRequest> OnGetCurrentGamesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CurrentGamesResult> OnGetCurrentGamesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> OnGetFriendLeaderboardAroundPlayerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> OnGetFriendLeaderboardAroundPlayerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetFriendLeaderboardRequest> OnGetFriendLeaderboardRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLeaderboardResult> OnGetFriendLeaderboardResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetFriendsListRequest> OnGetFriendsListRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetFriendsListResult> OnGetFriendsListResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GameServerRegionsRequest> OnGetGameServerRegionsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GameServerRegionsResult> OnGetGameServerRegionsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> OnGetLeaderboardAroundCharacterRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLeaderboardAroundCharacterResult> OnGetLeaderboardAroundCharacterResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> OnGetLeaderboardAroundPlayerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLeaderboardAroundPlayerResult> OnGetLeaderboardAroundPlayerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> OnGetLeaderboardForUserCharactersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> OnGetLeaderboardForUserCharactersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLeaderboardRequest> OnGetLeaderboardRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLeaderboardResult> OnGetLeaderboardResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPaymentTokenRequest> OnGetPaymentTokenRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPaymentTokenResult> OnGetPaymentTokenResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> OnGetPhotonAuthenticationTokenRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPhotonAuthenticationTokenResult> OnGetPhotonAuthenticationTokenResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayerCombinedInfoRequest> OnGetPlayerCombinedInfoRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayerCombinedInfoResult> OnGetPlayerCombinedInfoResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayerProfileRequest> OnGetPlayerProfileRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayerProfileResult> OnGetPlayerProfileResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayerSegmentsRequest> OnGetPlayerSegmentsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayerSegmentsResult> OnGetPlayerSegmentsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayerStatisticsRequest> OnGetPlayerStatisticsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayerStatisticsResult> OnGetPlayerStatisticsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> OnGetPlayerStatisticVersionsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayerStatisticVersionsResult> OnGetPlayerStatisticVersionsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayerTagsRequest> OnGetPlayerTagsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayerTagsResult> OnGetPlayerTagsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayerTradesRequest> OnGetPlayerTradesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayerTradesResponse> OnGetPlayerTradesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> OnGetPlayFabIDsFromFacebookIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> OnGetPlayFabIDsFromFacebookIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> OnGetPlayFabIDsFromGameCenterIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> OnGetPlayFabIDsFromGameCenterIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> OnGetPlayFabIDsFromGenericIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> OnGetPlayFabIDsFromGenericIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> OnGetPlayFabIDsFromGoogleIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> OnGetPlayFabIDsFromGoogleIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> OnGetPlayFabIDsFromKongregateIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> OnGetPlayFabIDsFromKongregateIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> OnGetPlayFabIDsFromPSNAccountIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> OnGetPlayFabIDsFromPSNAccountIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> OnGetPlayFabIDsFromSteamIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> OnGetPlayFabIDsFromSteamIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> OnGetPlayFabIDsFromTwitchIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> OnGetPlayFabIDsFromTwitchIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> OnGetPlayFabIDsFromXboxLiveIDsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> OnGetPlayFabIDsFromXboxLiveIDsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPublisherDataRequest> OnGetPublisherDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPublisherDataResult> OnGetPublisherDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetPurchaseRequest> OnGetPurchaseRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetPurchaseResult> OnGetPurchaseResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetSharedGroupDataRequest> OnGetSharedGroupDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetSharedGroupDataResult> OnGetSharedGroupDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetStoreItemsRequest> OnGetStoreItemsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetStoreItemsResult> OnGetStoreItemsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTimeRequest> OnGetTimeRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTimeResult> OnGetTimeResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTitleDataRequest> OnGetTitleDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTitleDataResult> OnGetTitleDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTitleNewsRequest> OnGetTitleNewsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTitleNewsResult> OnGetTitleNewsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTitlePublicKeyRequest> OnGetTitlePublicKeyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTitlePublicKeyResult> OnGetTitlePublicKeyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTradeStatusRequest> OnGetTradeStatusRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTradeStatusResponse> OnGetTradeStatusResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetUserDataRequest> OnGetUserDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetUserDataResult> OnGetUserDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetUserInventoryRequest> OnGetUserInventoryRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetUserInventoryResult> OnGetUserInventoryResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherReadOnlyDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherReadOnlyDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetUserDataRequest> OnGetUserReadOnlyDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetUserDataResult> OnGetUserReadOnlyDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabErrorEvent OnGlobalErrorEvent
	{
		[CompilerGenerated]
		 add { } //Length: 164
		[CompilerGenerated]
		 remove { } //Length: 164
	}

	public event PlayFabRequestEvent<GrantCharacterToUserRequest> OnGrantCharacterToUserRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GrantCharacterToUserResult> OnGrantCharacterToUserResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<AcceptGroupApplicationRequest> OnGroupsAcceptGroupApplicationRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsAcceptGroupApplicationResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<AcceptGroupInvitationRequest> OnGroupsAcceptGroupInvitationRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsAcceptGroupInvitationResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<AddMembersRequest> OnGroupsAddMembersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsAddMembersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ApplyToGroupRequest> OnGroupsApplyToGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ApplyToGroupResponse> OnGroupsApplyToGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<BlockEntityRequest> OnGroupsBlockEntityRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsBlockEntityResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ChangeMemberRoleRequest> OnGroupsChangeMemberRoleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsChangeMemberRoleResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateGroupRequest> OnGroupsCreateGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateGroupResponse> OnGroupsCreateGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateGroupRoleRequest> OnGroupsCreateRoleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateGroupRoleResponse> OnGroupsCreateRoleResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteGroupRequest> OnGroupsDeleteGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsDeleteGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteRoleRequest> OnGroupsDeleteRoleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsDeleteRoleResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetGroupRequest> OnGroupsGetGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetGroupResponse> OnGroupsGetGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InviteToGroupRequest> OnGroupsInviteToGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InviteToGroupResponse> OnGroupsInviteToGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<IsMemberRequest> OnGroupsIsMemberRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<IsMemberResponse> OnGroupsIsMemberResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListGroupApplicationsRequest> OnGroupsListGroupApplicationsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListGroupApplicationsResponse> OnGroupsListGroupApplicationsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListGroupBlocksRequest> OnGroupsListGroupBlocksRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListGroupBlocksResponse> OnGroupsListGroupBlocksResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListGroupInvitationsRequest> OnGroupsListGroupInvitationsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListGroupInvitationsResponse> OnGroupsListGroupInvitationsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListGroupMembersRequest> OnGroupsListGroupMembersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListGroupMembersResponse> OnGroupsListGroupMembersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListMembershipOpportunitiesRequest> OnGroupsListMembershipOpportunitiesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListMembershipOpportunitiesResponse> OnGroupsListMembershipOpportunitiesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListMembershipRequest> OnGroupsListMembershipRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListMembershipResponse> OnGroupsListMembershipResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<RemoveGroupApplicationRequest> OnGroupsRemoveGroupApplicationRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsRemoveGroupApplicationResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<RemoveGroupInvitationRequest> OnGroupsRemoveGroupInvitationRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsRemoveGroupInvitationResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<RemoveMembersRequest> OnGroupsRemoveMembersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsRemoveMembersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UnblockEntityRequest> OnGroupsUnblockEntityRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsUnblockEntityResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UpdateGroupRequest> OnGroupsUpdateGroupRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<UpdateGroupResponse> OnGroupsUpdateGroupResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UpdateGroupRoleRequest> OnGroupsUpdateRoleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<UpdateGroupRoleResponse> OnGroupsUpdateRoleResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetDetailsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<InsightsGetDetailsResponse> OnInsightsGetDetailsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetLimitsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<InsightsGetLimitsResponse> OnInsightsGetLimitsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<InsightsGetOperationStatusRequest> OnInsightsGetOperationStatusRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<InsightsGetOperationStatusResponse> OnInsightsGetOperationStatusResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<InsightsGetPendingOperationsRequest> OnInsightsGetPendingOperationsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<InsightsGetPendingOperationsResponse> OnInsightsGetPendingOperationsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<InsightsSetPerformanceRequest> OnInsightsSetPerformanceRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetPerformanceResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<InsightsSetStorageRetentionRequest> OnInsightsSetStorageRetentionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetStorageRetentionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<LinkAndroidDeviceIDRequest> OnLinkAndroidDeviceIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkAndroidDeviceIDResult> OnLinkAndroidDeviceIDResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkAppleRequest> OnLinkAppleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnLinkAppleResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkCustomIDRequest> OnLinkCustomIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkCustomIDResult> OnLinkCustomIDResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkFacebookAccountRequest> OnLinkFacebookAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkFacebookAccountResult> OnLinkFacebookAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> OnLinkFacebookInstantGamesIdRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkFacebookInstantGamesIdResult> OnLinkFacebookInstantGamesIdResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkGameCenterAccountRequest> OnLinkGameCenterAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkGameCenterAccountResult> OnLinkGameCenterAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkGoogleAccountRequest> OnLinkGoogleAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkGoogleAccountResult> OnLinkGoogleAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> OnLinkGooglePlayGamesServicesAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> OnLinkGooglePlayGamesServicesAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkIOSDeviceIDRequest> OnLinkIOSDeviceIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkIOSDeviceIDResult> OnLinkIOSDeviceIDResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkKongregateAccountRequest> OnLinkKongregateRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkKongregateAccountResult> OnLinkKongregateResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkNintendoServiceAccountRequest> OnLinkNintendoServiceAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnLinkNintendoServiceAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> OnLinkNintendoSwitchDeviceIdRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> OnLinkNintendoSwitchDeviceIdResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkOpenIdConnectRequest> OnLinkOpenIdConnectRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResult> OnLinkOpenIdConnectResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkPSNAccountRequest> OnLinkPSNAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkPSNAccountResult> OnLinkPSNAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkSteamAccountRequest> OnLinkSteamAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkSteamAccountResult> OnLinkSteamAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkTwitchAccountRequest> OnLinkTwitchRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkTwitchAccountResult> OnLinkTwitchResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkXboxAccountRequest> OnLinkXboxAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LinkXboxAccountResult> OnLinkXboxAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLanguageListRequest> OnLocalizationGetLanguageListRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetLanguageListResponse> OnLocalizationGetLanguageListResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<LoginResult> OnLoginResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> OnLoginWithAndroidDeviceIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithAppleRequest> OnLoginWithAppleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithCustomIDRequest> OnLoginWithCustomIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithEmailAddressRequest> OnLoginWithEmailAddressRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> OnLoginWithFacebookInstantGamesIdRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithFacebookRequest> OnLoginWithFacebookRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithGameCenterRequest> OnLoginWithGameCenterRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithGoogleAccountRequest> OnLoginWithGoogleAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> OnLoginWithGooglePlayGamesServicesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> OnLoginWithIOSDeviceIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithKongregateRequest> OnLoginWithKongregateRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> OnLoginWithNintendoServiceAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> OnLoginWithNintendoSwitchDeviceIdRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithOpenIdConnectRequest> OnLoginWithOpenIdConnectRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithPlayFabRequest> OnLoginWithPlayFabRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithPSNRequest> OnLoginWithPSNRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithSteamRequest> OnLoginWithSteamRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithTwitchRequest> OnLoginWithTwitchRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LoginWithXboxRequest> OnLoginWithXboxRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<MatchmakeRequest> OnMatchmakeRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<MatchmakeResult> OnMatchmakeResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CancelMatchmakingTicketRequest> OnMultiplayerCancelMatchmakingTicketRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CancelMatchmakingTicketResult> OnMultiplayerCancelMatchmakingTicketResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CancelServerBackfillTicketRequest> OnMultiplayerCancelServerBackfillTicketRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CancelServerBackfillTicketResult> OnMultiplayerCancelServerBackfillTicketResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateBuildAliasRequest> OnMultiplayerCreateBuildAliasRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerCreateBuildAliasResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> OnMultiplayerCreateBuildWithCustomContainerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateBuildWithCustomContainerResponse> OnMultiplayerCreateBuildWithCustomContainerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> OnMultiplayerCreateBuildWithManagedContainerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateBuildWithManagedContainerResponse> OnMultiplayerCreateBuildWithManagedContainerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> OnMultiplayerCreateBuildWithProcessBasedServerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateLobbyRequest> OnMultiplayerCreateLobbyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateLobbyResult> OnMultiplayerCreateLobbyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateMatchmakingTicketRequest> OnMultiplayerCreateMatchmakingTicketRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateMatchmakingTicketResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateRemoteUserRequest> OnMultiplayerCreateRemoteUserRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateRemoteUserResponse> OnMultiplayerCreateRemoteUserResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateServerBackfillTicketRequest> OnMultiplayerCreateServerBackfillTicketRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateServerBackfillTicketResult> OnMultiplayerCreateServerBackfillTicketResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> OnMultiplayerCreateServerMatchmakingTicketRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateServerMatchmakingTicketResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<DeleteAssetRequest> OnMultiplayerDeleteAssetRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteAssetResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<DeleteBuildAliasRequest> OnMultiplayerDeleteBuildAliasRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildAliasResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<DeleteBuildRegionRequest> OnMultiplayerDeleteBuildRegionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildRegionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<DeleteBuildRequest> OnMultiplayerDeleteBuildRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<DeleteCertificateRequest> OnMultiplayerDeleteCertificateRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteCertificateResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<DeleteContainerImageRequest> OnMultiplayerDeleteContainerImageRepositoryRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteContainerImageRepositoryResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<DeleteLobbyRequest> OnMultiplayerDeleteLobbyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerDeleteLobbyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<DeleteRemoteUserRequest> OnMultiplayerDeleteRemoteUserRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteRemoteUserResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> OnMultiplayerEnableMultiplayerServersForTitleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> OnMultiplayerEnableMultiplayerServersForTitleResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<FindFriendLobbiesRequest> OnMultiplayerFindFriendLobbiesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<FindFriendLobbiesResult> OnMultiplayerFindFriendLobbiesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<FindLobbiesRequest> OnMultiplayerFindLobbiesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<FindLobbiesResult> OnMultiplayerFindLobbiesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetAssetDownloadUrlRequest> OnMultiplayerGetAssetDownloadUrlRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetAssetDownloadUrlResponse> OnMultiplayerGetAssetDownloadUrlResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetAssetUploadUrlRequest> OnMultiplayerGetAssetUploadUrlRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetAssetUploadUrlResponse> OnMultiplayerGetAssetUploadUrlResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetBuildAliasRequest> OnMultiplayerGetBuildAliasRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerGetBuildAliasResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetBuildRequest> OnMultiplayerGetBuildRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetBuildResponse> OnMultiplayerGetBuildResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> OnMultiplayerGetContainerRegistryCredentialsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetContainerRegistryCredentialsResponse> OnMultiplayerGetContainerRegistryCredentialsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetLobbyRequest> OnMultiplayerGetLobbyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetLobbyResult> OnMultiplayerGetLobbyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetMatchmakingQueueRequest> OnMultiplayerGetMatchmakingQueueRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetMatchmakingQueueResult> OnMultiplayerGetMatchmakingQueueResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetMatchmakingTicketRequest> OnMultiplayerGetMatchmakingTicketRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetMatchmakingTicketResult> OnMultiplayerGetMatchmakingTicketResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetMatchRequest> OnMultiplayerGetMatchRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetMatchResult> OnMultiplayerGetMatchResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> OnMultiplayerGetMultiplayerServerDetailsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetMultiplayerServerDetailsResponse> OnMultiplayerGetMultiplayerServerDetailsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetMultiplayerServerLogsRequest> OnMultiplayerGetMultiplayerServerLogsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerServerLogsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetQueueStatisticsRequest> OnMultiplayerGetQueueStatisticsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetQueueStatisticsResult> OnMultiplayerGetQueueStatisticsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetRemoteLoginEndpointRequest> OnMultiplayerGetRemoteLoginEndpointRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetRemoteLoginEndpointResponse> OnMultiplayerGetRemoteLoginEndpointResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetServerBackfillTicketRequest> OnMultiplayerGetServerBackfillTicketRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetServerBackfillTicketResult> OnMultiplayerGetServerBackfillTicketResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<InviteToLobbyRequest> OnMultiplayerInviteToLobbyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerInviteToLobbyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<JoinArrangedLobbyRequest> OnMultiplayerJoinArrangedLobbyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinArrangedLobbyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<JoinLobbyRequest> OnMultiplayerJoinLobbyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinLobbyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<JoinMatchmakingTicketRequest> OnMultiplayerJoinMatchmakingTicketRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<JoinMatchmakingTicketResult> OnMultiplayerJoinMatchmakingTicketResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<LeaveLobbyRequest> OnMultiplayerLeaveLobbyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerLeaveLobbyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListArchivedMultiplayerServersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListArchivedMultiplayerServersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListAssetSummariesRequest> OnMultiplayerListAssetSummariesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListAssetSummariesResponse> OnMultiplayerListAssetSummariesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListBuildAliasesRequest> OnMultiplayerListBuildAliasesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListBuildAliasesResponse> OnMultiplayerListBuildAliasesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListBuildSummariesRequest> OnMultiplayerListBuildSummariesV2RequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListBuildSummariesResponse> OnMultiplayerListBuildSummariesV2ResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListCertificateSummariesRequest> OnMultiplayerListCertificateSummariesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListCertificateSummariesResponse> OnMultiplayerListCertificateSummariesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListContainerImagesRequest> OnMultiplayerListContainerImagesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListContainerImagesResponse> OnMultiplayerListContainerImagesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListContainerImageTagsRequest> OnMultiplayerListContainerImageTagsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListContainerImageTagsResponse> OnMultiplayerListContainerImageTagsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListMatchmakingQueuesRequest> OnMultiplayerListMatchmakingQueuesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListMatchmakingQueuesResult> OnMultiplayerListMatchmakingQueuesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> OnMultiplayerListMatchmakingTicketsForPlayerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListMultiplayerServersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListMultiplayerServersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListPartyQosServersRequest> OnMultiplayerListPartyQosServersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListPartyQosServersResponse> OnMultiplayerListPartyQosServersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListQosServersForTitleRequest> OnMultiplayerListQosServersForTitleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListQosServersForTitleResponse> OnMultiplayerListQosServersForTitleResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> OnMultiplayerListServerBackfillTicketsForPlayerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ListVirtualMachineSummariesRequest> OnMultiplayerListVirtualMachineSummariesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<ListVirtualMachineSummariesResponse> OnMultiplayerListVirtualMachineSummariesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<RemoveMatchmakingQueueRequest> OnMultiplayerRemoveMatchmakingQueueRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<RemoveMatchmakingQueueResult> OnMultiplayerRemoveMatchmakingQueueResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<RemoveMemberFromLobbyRequest> OnMultiplayerRemoveMemberRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerRemoveMemberResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<RequestMultiplayerServerRequest> OnMultiplayerRequestMultiplayerServerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<RequestMultiplayerServerResponse> OnMultiplayerRequestMultiplayerServerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> OnMultiplayerRolloverContainerRegistryCredentialsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<SetMatchmakingQueueRequest> OnMultiplayerSetMatchmakingQueueRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<SetMatchmakingQueueResult> OnMultiplayerSetMatchmakingQueueResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<ShutdownMultiplayerServerRequest> OnMultiplayerShutdownMultiplayerServerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerShutdownMultiplayerServerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<SubscribeToLobbyResourceRequest> OnMultiplayerSubscribeToLobbyResourceRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<SubscribeToLobbyResourceResult> OnMultiplayerSubscribeToLobbyResourceResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<SubscribeToMatchResourceRequest> OnMultiplayerSubscribeToMatchmakingResourceRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<SubscribeToMatchResourceResult> OnMultiplayerSubscribeToMatchmakingResourceResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUnsubscribeFromLobbyResourceResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<UnsubscribeFromMatchResourceResult> OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UntagContainerImageRequest> OnMultiplayerUntagContainerImageRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUntagContainerImageResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UpdateBuildAliasRequest> OnMultiplayerUpdateBuildAliasRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerUpdateBuildAliasResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UpdateBuildNameRequest> OnMultiplayerUpdateBuildNameRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildNameResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UpdateBuildRegionRequest> OnMultiplayerUpdateBuildRegionRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildRegionResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UpdateBuildRegionsRequest> OnMultiplayerUpdateBuildRegionsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildRegionsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UpdateLobbyRequest> OnMultiplayerUpdateLobbyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUpdateLobbyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<UploadCertificateRequest> OnMultiplayerUploadCertificateRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUploadCertificateResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<OpenTradeRequest> OnOpenTradeRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<OpenTradeResponse> OnOpenTradeResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<PayForPurchaseRequest> OnPayForPurchaseRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<PayForPurchaseResult> OnPayForPurchaseResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetGlobalPolicyRequest> OnProfilesGetGlobalPolicyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetGlobalPolicyResponse> OnProfilesGetGlobalPolicyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetEntityProfileRequest> OnProfilesGetProfileRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetEntityProfileResponse> OnProfilesGetProfileResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetEntityProfilesRequest> OnProfilesGetProfilesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetEntityProfilesResponse> OnProfilesGetProfilesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<SetGlobalPolicyRequest> OnProfilesSetGlobalPolicyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<SetGlobalPolicyResponse> OnProfilesSetGlobalPolicyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<SetProfileLanguageRequest> OnProfilesSetProfileLanguageRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<SetProfileLanguageResponse> OnProfilesSetProfileLanguageResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<SetEntityProfilePolicyRequest> OnProfilesSetProfilePolicyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabResultEvent<SetEntityProfilePolicyResponse> OnProfilesSetProfilePolicyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event PlayFabRequestEvent<PurchaseItemRequest> OnPurchaseItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<PurchaseItemResult> OnPurchaseItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RedeemCouponRequest> OnRedeemCouponRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RedeemCouponResult> OnRedeemCouponResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RefreshPSNAuthTokenRequest> OnRefreshPSNAuthTokenRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnRefreshPSNAuthTokenResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> OnRegisterForIOSPushNotificationRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RegisterForIOSPushNotificationResult> OnRegisterForIOSPushNotificationResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RegisterPlayFabUserRequest> OnRegisterPlayFabUserRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RegisterPlayFabUserResult> OnRegisterPlayFabUserResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveContactEmailRequest> OnRemoveContactEmailRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RemoveContactEmailResult> OnRemoveContactEmailResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveFriendRequest> OnRemoveFriendRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RemoveFriendResult> OnRemoveFriendResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveGenericIDRequest> OnRemoveGenericIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RemoveGenericIDResult> OnRemoveGenericIDResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveSharedGroupMembersRequest> OnRemoveSharedGroupMembersRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RemoveSharedGroupMembersResult> OnRemoveSharedGroupMembersResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ReportAdActivityRequest> OnReportAdActivityRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ReportAdActivityResult> OnReportAdActivityResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeviceInfoRequest> OnReportDeviceInfoRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnReportDeviceInfoResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ReportPlayerClientRequest> OnReportPlayerRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ReportPlayerClientResult> OnReportPlayerResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RestoreIOSPurchasesRequest> OnRestoreIOSPurchasesRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RestoreIOSPurchasesResult> OnRestoreIOSPurchasesResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RewardAdActivityRequest> OnRewardAdActivityRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RewardAdActivityResult> OnRewardAdActivityResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SendAccountRecoveryEmailRequest> OnSendAccountRecoveryEmailRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SendAccountRecoveryEmailResult> OnSendAccountRecoveryEmailResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetFriendTagsRequest> OnSetFriendTagsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetFriendTagsResult> OnSetFriendTagsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetPlayerSecretRequest> OnSetPlayerSecretRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetPlayerSecretResult> OnSetPlayerSecretResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<StartPurchaseRequest> OnStartPurchaseRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<StartPurchaseResult> OnStartPurchaseResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> OnSubtractUserVirtualCurrencyRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnSubtractUserVirtualCurrencyResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> OnUnlinkAndroidDeviceIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkAndroidDeviceIDResult> OnUnlinkAndroidDeviceIDResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkAppleRequest> OnUnlinkAppleRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnUnlinkAppleResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkCustomIDRequest> OnUnlinkCustomIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkCustomIDResult> OnUnlinkCustomIDResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkFacebookAccountRequest> OnUnlinkFacebookAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkFacebookAccountResult> OnUnlinkFacebookAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> OnUnlinkFacebookInstantGamesIdRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> OnUnlinkFacebookInstantGamesIdResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkGameCenterAccountRequest> OnUnlinkGameCenterAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkGameCenterAccountResult> OnUnlinkGameCenterAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkGoogleAccountRequest> OnUnlinkGoogleAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkGoogleAccountResult> OnUnlinkGoogleAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> OnUnlinkGooglePlayGamesServicesAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> OnUnlinkGooglePlayGamesServicesAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> OnUnlinkIOSDeviceIDRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkIOSDeviceIDResult> OnUnlinkIOSDeviceIDResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkKongregateAccountRequest> OnUnlinkKongregateRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkKongregateAccountResult> OnUnlinkKongregateResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> OnUnlinkNintendoServiceAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnUnlinkNintendoServiceAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> OnUnlinkNintendoSwitchDeviceIdRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> OnUnlinkNintendoSwitchDeviceIdResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkOpenIdConnectRequest> OnUnlinkOpenIdConnectRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnUnlinkOpenIdConnectResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkPSNAccountRequest> OnUnlinkPSNAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkPSNAccountResult> OnUnlinkPSNAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkSteamAccountRequest> OnUnlinkSteamAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkSteamAccountResult> OnUnlinkSteamAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkTwitchAccountRequest> OnUnlinkTwitchRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkTwitchAccountResult> OnUnlinkTwitchResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkXboxAccountRequest> OnUnlinkXboxAccountRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlinkXboxAccountResult> OnUnlinkXboxAccountResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlockContainerInstanceRequest> OnUnlockContainerInstanceRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerInstanceResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlockContainerItemRequest> OnUnlockContainerItemRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerItemResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateAvatarUrlRequest> OnUpdateAvatarUrlRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnUpdateAvatarUrlResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateCharacterDataRequest> OnUpdateCharacterDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateCharacterDataResult> OnUpdateCharacterDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateCharacterStatisticsRequest> OnUpdateCharacterStatisticsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateCharacterStatisticsResult> OnUpdateCharacterStatisticsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdatePlayerStatisticsRequest> OnUpdatePlayerStatisticsRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdatePlayerStatisticsResult> OnUpdatePlayerStatisticsResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateSharedGroupDataRequest> OnUpdateSharedGroupDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateSharedGroupDataResult> OnUpdateSharedGroupDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserPublisherDataRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserPublisherDataResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> OnUpdateUserTitleDisplayNameRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateUserTitleDisplayNameResult> OnUpdateUserTitleDisplayNameResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ValidateAmazonReceiptRequest> OnValidateAmazonIAPReceiptRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ValidateAmazonReceiptResult> OnValidateAmazonIAPReceiptResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> OnValidateGooglePlayPurchaseRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ValidateGooglePlayPurchaseResult> OnValidateGooglePlayPurchaseResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ValidateIOSReceiptRequest> OnValidateIOSReceiptRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ValidateIOSReceiptResult> OnValidateIOSReceiptResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ValidateWindowsReceiptRequest> OnValidateWindowsStoreReceiptRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ValidateWindowsReceiptResult> OnValidateWindowsStoreReceiptResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<WriteClientCharacterEventRequest> OnWriteCharacterEventRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<WriteEventResponse> OnWriteCharacterEventResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<WriteClientPlayerEventRequest> OnWritePlayerEventRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<WriteEventResponse> OnWritePlayerEventResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<WriteTitleEventRequest> OnWriteTitleEventRequestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<WriteEventResponse> OnWriteTitleEventResultEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	private PlayFabEvents() { }

	[CompilerGenerated]
	public void add_OnAcceptTradeRequestEvent(PlayFabRequestEvent<AcceptTradeRequest> value) { }

	[CompilerGenerated]
	public void add_OnAcceptTradeResultEvent(PlayFabResultEvent<AcceptTradeResponse> value) { }

	[CompilerGenerated]
	public void add_OnAddFriendRequestEvent(PlayFabRequestEvent<AddFriendRequest> value) { }

	[CompilerGenerated]
	public void add_OnAddFriendResultEvent(PlayFabResultEvent<AddFriendResult> value) { }

	[CompilerGenerated]
	public void add_OnAddGenericIDRequestEvent(PlayFabRequestEvent<AddGenericIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnAddGenericIDResultEvent(PlayFabResultEvent<AddGenericIDResult> value) { }

	[CompilerGenerated]
	public void add_OnAddOrUpdateContactEmailRequestEvent(PlayFabRequestEvent<AddOrUpdateContactEmailRequest> value) { }

	[CompilerGenerated]
	public void add_OnAddOrUpdateContactEmailResultEvent(PlayFabResultEvent<AddOrUpdateContactEmailResult> value) { }

	[CompilerGenerated]
	public void add_OnAddSharedGroupMembersRequestEvent(PlayFabRequestEvent<AddSharedGroupMembersRequest> value) { }

	[CompilerGenerated]
	public void add_OnAddSharedGroupMembersResultEvent(PlayFabResultEvent<AddSharedGroupMembersResult> value) { }

	[CompilerGenerated]
	public void add_OnAddUsernamePasswordRequestEvent(PlayFabRequestEvent<AddUsernamePasswordRequest> value) { }

	[CompilerGenerated]
	public void add_OnAddUsernamePasswordResultEvent(PlayFabResultEvent<AddUsernamePasswordResult> value) { }

	[CompilerGenerated]
	public void add_OnAddUserVirtualCurrencyRequestEvent(PlayFabRequestEvent<AddUserVirtualCurrencyRequest> value) { }

	[CompilerGenerated]
	public void add_OnAddUserVirtualCurrencyResultEvent(PlayFabResultEvent<ModifyUserVirtualCurrencyResult> value) { }

	[CompilerGenerated]
	public void add_OnAndroidDevicePushNotificationRegistrationRequestEvent(PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> value) { }

	[CompilerGenerated]
	public void add_OnAndroidDevicePushNotificationRegistrationResultEvent(PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> value) { }

	[CompilerGenerated]
	public void add_OnAttributeInstallRequestEvent(PlayFabRequestEvent<AttributeInstallRequest> value) { }

	[CompilerGenerated]
	public void add_OnAttributeInstallResultEvent(PlayFabResultEvent<AttributeInstallResult> value) { }

	[CompilerGenerated]
	public void add_OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent(PlayFabRequestEvent<AuthenticateCustomIdRequest> value) { }

	[CompilerGenerated]
	public void add_OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent(PlayFabResultEvent<AuthenticateCustomIdResult> value) { }

	[CompilerGenerated]
	public void add_OnAuthenticationDeleteRequestEvent(PlayFabRequestEvent<DeleteRequest> value) { }

	[CompilerGenerated]
	public void add_OnAuthenticationDeleteResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnAuthenticationGetEntityTokenRequestEvent(PlayFabRequestEvent<GetEntityTokenRequest> value) { }

	[CompilerGenerated]
	public void add_OnAuthenticationGetEntityTokenResultEvent(PlayFabResultEvent<GetEntityTokenResponse> value) { }

	[CompilerGenerated]
	public void add_OnAuthenticationValidateEntityTokenRequestEvent(PlayFabRequestEvent<ValidateEntityTokenRequest> value) { }

	[CompilerGenerated]
	public void add_OnAuthenticationValidateEntityTokenResultEvent(PlayFabResultEvent<ValidateEntityTokenResponse> value) { }

	[CompilerGenerated]
	public void add_OnCancelTradeRequestEvent(PlayFabRequestEvent<CancelTradeRequest> value) { }

	[CompilerGenerated]
	public void add_OnCancelTradeResultEvent(PlayFabResultEvent<CancelTradeResponse> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptExecuteEntityCloudScriptRequestEvent(PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptExecuteEntityCloudScriptResultEvent(PlayFabResultEvent<ExecuteCloudScriptResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptExecuteFunctionRequestEvent(PlayFabRequestEvent<ExecuteFunctionRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptExecuteFunctionResultEvent(PlayFabResultEvent<ExecuteFunctionResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptGetFunctionRequestEvent(PlayFabRequestEvent<GetFunctionRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptGetFunctionResultEvent(PlayFabResultEvent<GetFunctionResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptListFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptListFunctionsResultEvent(PlayFabResultEvent<ListFunctionsResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptListHttpFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptListHttpFunctionsResultEvent(PlayFabResultEvent<ListHttpFunctionsResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptListQueuedFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptListQueuedFunctionsResultEvent(PlayFabResultEvent<ListQueuedFunctionsResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent(PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent(PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent(PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent(PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptPostFunctionResultForScheduledTaskResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptRegisterHttpFunctionRequestEvent(PlayFabRequestEvent<RegisterHttpFunctionRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptRegisterHttpFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptRegisterQueuedFunctionRequestEvent(PlayFabRequestEvent<RegisterQueuedFunctionRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptRegisterQueuedFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptUnregisterFunctionRequestEvent(PlayFabRequestEvent<UnregisterFunctionRequest> value) { }

	[CompilerGenerated]
	public void add_OnCloudScriptUnregisterFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnConfirmPurchaseRequestEvent(PlayFabRequestEvent<ConfirmPurchaseRequest> value) { }

	[CompilerGenerated]
	public void add_OnConfirmPurchaseResultEvent(PlayFabResultEvent<ConfirmPurchaseResult> value) { }

	[CompilerGenerated]
	public void add_OnConsumeItemRequestEvent(PlayFabRequestEvent<ConsumeItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnConsumeItemResultEvent(PlayFabResultEvent<ConsumeItemResult> value) { }

	[CompilerGenerated]
	public void add_OnConsumeMicrosoftStoreEntitlementsRequestEvent(PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> value) { }

	[CompilerGenerated]
	public void add_OnConsumeMicrosoftStoreEntitlementsResultEvent(PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> value) { }

	[CompilerGenerated]
	public void add_OnConsumePS5EntitlementsRequestEvent(PlayFabRequestEvent<ConsumePS5EntitlementsRequest> value) { }

	[CompilerGenerated]
	public void add_OnConsumePS5EntitlementsResultEvent(PlayFabResultEvent<ConsumePS5EntitlementsResult> value) { }

	[CompilerGenerated]
	public void add_OnConsumePSNEntitlementsRequestEvent(PlayFabRequestEvent<ConsumePSNEntitlementsRequest> value) { }

	[CompilerGenerated]
	public void add_OnConsumePSNEntitlementsResultEvent(PlayFabResultEvent<ConsumePSNEntitlementsResult> value) { }

	[CompilerGenerated]
	public void add_OnConsumeXboxEntitlementsRequestEvent(PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> value) { }

	[CompilerGenerated]
	public void add_OnConsumeXboxEntitlementsResultEvent(PlayFabResultEvent<ConsumeXboxEntitlementsResult> value) { }

	[CompilerGenerated]
	public void add_OnCreateSharedGroupRequestEvent(PlayFabRequestEvent<CreateSharedGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnCreateSharedGroupResultEvent(PlayFabResultEvent<CreateSharedGroupResult> value) { }

	[CompilerGenerated]
	public void add_OnDataAbortFileUploadsRequestEvent(PlayFabRequestEvent<AbortFileUploadsRequest> value) { }

	[CompilerGenerated]
	public void add_OnDataAbortFileUploadsResultEvent(PlayFabResultEvent<AbortFileUploadsResponse> value) { }

	[CompilerGenerated]
	public void add_OnDataDeleteFilesRequestEvent(PlayFabRequestEvent<DeleteFilesRequest> value) { }

	[CompilerGenerated]
	public void add_OnDataDeleteFilesResultEvent(PlayFabResultEvent<DeleteFilesResponse> value) { }

	[CompilerGenerated]
	public void add_OnDataFinalizeFileUploadsRequestEvent(PlayFabRequestEvent<FinalizeFileUploadsRequest> value) { }

	[CompilerGenerated]
	public void add_OnDataFinalizeFileUploadsResultEvent(PlayFabResultEvent<FinalizeFileUploadsResponse> value) { }

	[CompilerGenerated]
	public void add_OnDataGetFilesRequestEvent(PlayFabRequestEvent<GetFilesRequest> value) { }

	[CompilerGenerated]
	public void add_OnDataGetFilesResultEvent(PlayFabResultEvent<GetFilesResponse> value) { }

	[CompilerGenerated]
	public void add_OnDataGetObjectsRequestEvent(PlayFabRequestEvent<GetObjectsRequest> value) { }

	[CompilerGenerated]
	public void add_OnDataGetObjectsResultEvent(PlayFabResultEvent<GetObjectsResponse> value) { }

	[CompilerGenerated]
	public void add_OnDataInitiateFileUploadsRequestEvent(PlayFabRequestEvent<InitiateFileUploadsRequest> value) { }

	[CompilerGenerated]
	public void add_OnDataInitiateFileUploadsResultEvent(PlayFabResultEvent<InitiateFileUploadsResponse> value) { }

	[CompilerGenerated]
	public void add_OnDataSetObjectsRequestEvent(PlayFabRequestEvent<SetObjectsRequest> value) { }

	[CompilerGenerated]
	public void add_OnDataSetObjectsResultEvent(PlayFabResultEvent<SetObjectsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyAddInventoryItemsRequestEvent(PlayFabRequestEvent<AddInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyAddInventoryItemsResultEvent(PlayFabResultEvent<AddInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyCreateDraftItemRequestEvent(PlayFabRequestEvent<CreateDraftItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyCreateDraftItemResultEvent(PlayFabResultEvent<CreateDraftItemResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyCreateUploadUrlsRequestEvent(PlayFabRequestEvent<CreateUploadUrlsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyCreateUploadUrlsResultEvent(PlayFabResultEvent<CreateUploadUrlsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyDeleteEntityItemReviewsRequestEvent(PlayFabRequestEvent<DeleteEntityItemReviewsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyDeleteEntityItemReviewsResultEvent(PlayFabResultEvent<DeleteEntityItemReviewsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyDeleteInventoryCollectionRequestEvent(PlayFabRequestEvent<DeleteInventoryCollectionRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyDeleteInventoryCollectionResultEvent(PlayFabResultEvent<DeleteInventoryCollectionResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyDeleteInventoryItemsRequestEvent(PlayFabRequestEvent<DeleteInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyDeleteInventoryItemsResultEvent(PlayFabResultEvent<DeleteInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyDeleteItemRequestEvent(PlayFabRequestEvent<DeleteItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyDeleteItemResultEvent(PlayFabResultEvent<DeleteItemResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyExecuteInventoryOperationsRequestEvent(PlayFabRequestEvent<ExecuteInventoryOperationsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyExecuteInventoryOperationsResultEvent(PlayFabResultEvent<ExecuteInventoryOperationsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetCatalogConfigRequestEvent(PlayFabRequestEvent<GetCatalogConfigRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetCatalogConfigResultEvent(PlayFabResultEvent<GetCatalogConfigResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetDraftItemRequestEvent(PlayFabRequestEvent<GetDraftItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetDraftItemResultEvent(PlayFabResultEvent<GetDraftItemResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetDraftItemsRequestEvent(PlayFabRequestEvent<GetDraftItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetDraftItemsResultEvent(PlayFabResultEvent<GetDraftItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetEntityDraftItemsRequestEvent(PlayFabRequestEvent<GetEntityDraftItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetEntityDraftItemsResultEvent(PlayFabResultEvent<GetEntityDraftItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetEntityItemReviewRequestEvent(PlayFabRequestEvent<GetEntityItemReviewRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetEntityItemReviewResultEvent(PlayFabResultEvent<GetEntityItemReviewResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetInventoryCollectionIdsRequestEvent(PlayFabRequestEvent<GetInventoryCollectionIdsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetInventoryCollectionIdsResultEvent(PlayFabResultEvent<GetInventoryCollectionIdsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetInventoryItemsRequestEvent(PlayFabRequestEvent<GetInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetInventoryItemsResultEvent(PlayFabResultEvent<GetInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemContainersRequestEvent(PlayFabRequestEvent<GetItemContainersRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemContainersResultEvent(PlayFabResultEvent<GetItemContainersResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemModerationStateRequestEvent(PlayFabRequestEvent<GetItemModerationStateRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemModerationStateResultEvent(PlayFabResultEvent<GetItemModerationStateResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemPublishStatusRequestEvent(PlayFabRequestEvent<GetItemPublishStatusRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemPublishStatusResultEvent(PlayFabResultEvent<GetItemPublishStatusResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemRequestEvent(PlayFabRequestEvent<GetItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemResultEvent(PlayFabResultEvent<GetItemResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemReviewsRequestEvent(PlayFabRequestEvent<GetItemReviewsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemReviewsResultEvent(PlayFabResultEvent<GetItemReviewsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemReviewSummaryRequestEvent(PlayFabRequestEvent<GetItemReviewSummaryRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemReviewSummaryResultEvent(PlayFabResultEvent<GetItemReviewSummaryResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemsRequestEvent(PlayFabRequestEvent<GetItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetItemsResultEvent(PlayFabResultEvent<GetItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetMicrosoftStoreAccessTokensRequestEvent(PlayFabRequestEvent<GetMicrosoftStoreAccessTokensRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyGetMicrosoftStoreAccessTokensResultEvent(PlayFabResultEvent<GetMicrosoftStoreAccessTokensResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyPublishDraftItemRequestEvent(PlayFabRequestEvent<PublishDraftItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyPublishDraftItemResultEvent(PlayFabResultEvent<PublishDraftItemResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyPurchaseInventoryItemsRequestEvent(PlayFabRequestEvent<PurchaseInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyPurchaseInventoryItemsResultEvent(PlayFabResultEvent<PurchaseInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemGooglePlayInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemGooglePlayInventoryItemsResultEvent(PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemNintendoEShopInventoryItemsResultEvent(PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemSteamInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyRedeemSteamInventoryItemsResultEvent(PlayFabResultEvent<RedeemSteamInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyReportItemRequestEvent(PlayFabRequestEvent<ReportItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyReportItemResultEvent(PlayFabResultEvent<ReportItemResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyReportItemReviewRequestEvent(PlayFabRequestEvent<ReportItemReviewRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyReportItemReviewResultEvent(PlayFabResultEvent<ReportItemReviewResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyReviewItemRequestEvent(PlayFabRequestEvent<ReviewItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyReviewItemResultEvent(PlayFabResultEvent<ReviewItemResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomySearchItemsRequestEvent(PlayFabRequestEvent<SearchItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomySearchItemsResultEvent(PlayFabResultEvent<SearchItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomySetItemModerationStateRequestEvent(PlayFabRequestEvent<SetItemModerationStateRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomySetItemModerationStateResultEvent(PlayFabResultEvent<SetItemModerationStateResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomySubmitItemReviewVoteRequestEvent(PlayFabRequestEvent<SubmitItemReviewVoteRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomySubmitItemReviewVoteResultEvent(PlayFabResultEvent<SubmitItemReviewVoteResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomySubtractInventoryItemsRequestEvent(PlayFabRequestEvent<SubtractInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomySubtractInventoryItemsResultEvent(PlayFabResultEvent<SubtractInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyTakedownItemReviewsRequestEvent(PlayFabRequestEvent<TakedownItemReviewsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyTakedownItemReviewsResultEvent(PlayFabResultEvent<TakedownItemReviewsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyTransferInventoryItemsRequestEvent(PlayFabRequestEvent<TransferInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyTransferInventoryItemsResultEvent(PlayFabResultEvent<TransferInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyUpdateCatalogConfigRequestEvent(PlayFabRequestEvent<UpdateCatalogConfigRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyUpdateCatalogConfigResultEvent(PlayFabResultEvent<UpdateCatalogConfigResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyUpdateDraftItemRequestEvent(PlayFabRequestEvent<UpdateDraftItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyUpdateDraftItemResultEvent(PlayFabResultEvent<UpdateDraftItemResponse> value) { }

	[CompilerGenerated]
	public void add_OnEconomyUpdateInventoryItemsRequestEvent(PlayFabRequestEvent<UpdateInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEconomyUpdateInventoryItemsResultEvent(PlayFabResultEvent<UpdateInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEventsWriteEventsRequestEvent(PlayFabRequestEvent<WriteEventsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEventsWriteEventsResultEvent(PlayFabResultEvent<WriteEventsResponse> value) { }

	[CompilerGenerated]
	public void add_OnEventsWriteTelemetryEventsRequestEvent(PlayFabRequestEvent<WriteEventsRequest> value) { }

	[CompilerGenerated]
	public void add_OnEventsWriteTelemetryEventsResultEvent(PlayFabResultEvent<WriteEventsResponse> value) { }

	[CompilerGenerated]
	public void add_OnExecuteCloudScriptRequestEvent(PlayFabRequestEvent<ExecuteCloudScriptRequest> value) { }

	[CompilerGenerated]
	public void add_OnExecuteCloudScriptResultEvent(PlayFabResultEvent<ExecuteCloudScriptResult> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationCreateExclusionGroupRequestEvent(PlayFabRequestEvent<CreateExclusionGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationCreateExclusionGroupResultEvent(PlayFabResultEvent<CreateExclusionGroupResult> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationCreateExperimentRequestEvent(PlayFabRequestEvent<CreateExperimentRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationCreateExperimentResultEvent(PlayFabResultEvent<CreateExperimentResult> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationDeleteExclusionGroupRequestEvent(PlayFabRequestEvent<DeleteExclusionGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationDeleteExclusionGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationDeleteExperimentRequestEvent(PlayFabRequestEvent<DeleteExperimentRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationDeleteExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetExclusionGroupsRequestEvent(PlayFabRequestEvent<GetExclusionGroupsRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetExclusionGroupsResultEvent(PlayFabResultEvent<GetExclusionGroupsResult> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetExclusionGroupTrafficRequestEvent(PlayFabRequestEvent<GetExclusionGroupTrafficRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetExclusionGroupTrafficResultEvent(PlayFabResultEvent<GetExclusionGroupTrafficResult> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetExperimentsRequestEvent(PlayFabRequestEvent<GetExperimentsRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetExperimentsResultEvent(PlayFabResultEvent<GetExperimentsResult> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetLatestScorecardRequestEvent(PlayFabRequestEvent<GetLatestScorecardRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetLatestScorecardResultEvent(PlayFabResultEvent<GetLatestScorecardResult> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetTreatmentAssignmentRequestEvent(PlayFabRequestEvent<GetTreatmentAssignmentRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationGetTreatmentAssignmentResultEvent(PlayFabResultEvent<GetTreatmentAssignmentResult> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationStartExperimentRequestEvent(PlayFabRequestEvent<StartExperimentRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationStartExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationStopExperimentRequestEvent(PlayFabRequestEvent<StopExperimentRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationStopExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationUpdateExclusionGroupRequestEvent(PlayFabRequestEvent<UpdateExclusionGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationUpdateExclusionGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationUpdateExperimentRequestEvent(PlayFabRequestEvent<UpdateExperimentRequest> value) { }

	[CompilerGenerated]
	public void add_OnExperimentationUpdateExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGetAccountInfoRequestEvent(PlayFabRequestEvent<GetAccountInfoRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetAccountInfoResultEvent(PlayFabResultEvent<GetAccountInfoResult> value) { }

	[CompilerGenerated]
	public void add_OnGetAdPlacementsRequestEvent(PlayFabRequestEvent<GetAdPlacementsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetAdPlacementsResultEvent(PlayFabResultEvent<GetAdPlacementsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetAllUsersCharactersRequestEvent(PlayFabRequestEvent<ListUsersCharactersRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetAllUsersCharactersResultEvent(PlayFabResultEvent<ListUsersCharactersResult> value) { }

	[CompilerGenerated]
	public void add_OnGetCatalogItemsRequestEvent(PlayFabRequestEvent<GetCatalogItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetCatalogItemsResultEvent(PlayFabResultEvent<GetCatalogItemsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterDataRequestEvent(PlayFabRequestEvent<GetCharacterDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterDataResultEvent(PlayFabResultEvent<GetCharacterDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterInventoryRequestEvent(PlayFabRequestEvent<GetCharacterInventoryRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterInventoryResultEvent(PlayFabResultEvent<GetCharacterInventoryResult> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterLeaderboardRequestEvent(PlayFabRequestEvent<GetCharacterLeaderboardRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterLeaderboardResultEvent(PlayFabResultEvent<GetCharacterLeaderboardResult> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterReadOnlyDataRequestEvent(PlayFabRequestEvent<GetCharacterDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterReadOnlyDataResultEvent(PlayFabResultEvent<GetCharacterDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterStatisticsRequestEvent(PlayFabRequestEvent<GetCharacterStatisticsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetCharacterStatisticsResultEvent(PlayFabResultEvent<GetCharacterStatisticsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetContentDownloadUrlRequestEvent(PlayFabRequestEvent<GetContentDownloadUrlRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetContentDownloadUrlResultEvent(PlayFabResultEvent<GetContentDownloadUrlResult> value) { }

	[CompilerGenerated]
	public void add_OnGetCurrentGamesRequestEvent(PlayFabRequestEvent<CurrentGamesRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetCurrentGamesResultEvent(PlayFabResultEvent<CurrentGamesResult> value) { }

	[CompilerGenerated]
	public void add_OnGetFriendLeaderboardAroundPlayerRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetFriendLeaderboardAroundPlayerResultEvent(PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> value) { }

	[CompilerGenerated]
	public void add_OnGetFriendLeaderboardRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetFriendLeaderboardResultEvent(PlayFabResultEvent<GetLeaderboardResult> value) { }

	[CompilerGenerated]
	public void add_OnGetFriendsListRequestEvent(PlayFabRequestEvent<GetFriendsListRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetFriendsListResultEvent(PlayFabResultEvent<GetFriendsListResult> value) { }

	[CompilerGenerated]
	public void add_OnGetGameServerRegionsRequestEvent(PlayFabRequestEvent<GameServerRegionsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetGameServerRegionsResultEvent(PlayFabResultEvent<GameServerRegionsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetLeaderboardAroundCharacterRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetLeaderboardAroundCharacterResultEvent(PlayFabResultEvent<GetLeaderboardAroundCharacterResult> value) { }

	[CompilerGenerated]
	public void add_OnGetLeaderboardAroundPlayerRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetLeaderboardAroundPlayerResultEvent(PlayFabResultEvent<GetLeaderboardAroundPlayerResult> value) { }

	[CompilerGenerated]
	public void add_OnGetLeaderboardForUserCharactersRequestEvent(PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetLeaderboardForUserCharactersResultEvent(PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> value) { }

	[CompilerGenerated]
	public void add_OnGetLeaderboardRequestEvent(PlayFabRequestEvent<GetLeaderboardRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetLeaderboardResultEvent(PlayFabResultEvent<GetLeaderboardResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPaymentTokenRequestEvent(PlayFabRequestEvent<GetPaymentTokenRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPaymentTokenResultEvent(PlayFabResultEvent<GetPaymentTokenResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPhotonAuthenticationTokenRequestEvent(PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPhotonAuthenticationTokenResultEvent(PlayFabResultEvent<GetPhotonAuthenticationTokenResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerCombinedInfoRequestEvent(PlayFabRequestEvent<GetPlayerCombinedInfoRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerCombinedInfoResultEvent(PlayFabResultEvent<GetPlayerCombinedInfoResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerProfileRequestEvent(PlayFabRequestEvent<GetPlayerProfileRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerProfileResultEvent(PlayFabResultEvent<GetPlayerProfileResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerSegmentsRequestEvent(PlayFabRequestEvent<GetPlayerSegmentsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerSegmentsResultEvent(PlayFabResultEvent<GetPlayerSegmentsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerStatisticsRequestEvent(PlayFabRequestEvent<GetPlayerStatisticsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerStatisticsResultEvent(PlayFabResultEvent<GetPlayerStatisticsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerStatisticVersionsRequestEvent(PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerStatisticVersionsResultEvent(PlayFabResultEvent<GetPlayerStatisticVersionsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerTagsRequestEvent(PlayFabRequestEvent<GetPlayerTagsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerTagsResultEvent(PlayFabResultEvent<GetPlayerTagsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerTradesRequestEvent(PlayFabRequestEvent<GetPlayerTradesRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayerTradesResultEvent(PlayFabResultEvent<GetPlayerTradesResponse> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromFacebookIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromFacebookIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromGameCenterIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromGameCenterIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromGenericIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromGenericIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromGoogleIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromGoogleIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromKongregateIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromKongregateIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromPSNAccountIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromPSNAccountIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromSteamIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromSteamIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromTwitchIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromTwitchIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromXboxLiveIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPlayFabIDsFromXboxLiveIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPublisherDataRequestEvent(PlayFabRequestEvent<GetPublisherDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPublisherDataResultEvent(PlayFabResultEvent<GetPublisherDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGetPurchaseRequestEvent(PlayFabRequestEvent<GetPurchaseRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetPurchaseResultEvent(PlayFabResultEvent<GetPurchaseResult> value) { }

	[CompilerGenerated]
	public void add_OnGetSharedGroupDataRequestEvent(PlayFabRequestEvent<GetSharedGroupDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetSharedGroupDataResultEvent(PlayFabResultEvent<GetSharedGroupDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGetStoreItemsRequestEvent(PlayFabRequestEvent<GetStoreItemsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetStoreItemsResultEvent(PlayFabResultEvent<GetStoreItemsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetTimeRequestEvent(PlayFabRequestEvent<GetTimeRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetTimeResultEvent(PlayFabResultEvent<GetTimeResult> value) { }

	[CompilerGenerated]
	public void add_OnGetTitleDataRequestEvent(PlayFabRequestEvent<GetTitleDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetTitleDataResultEvent(PlayFabResultEvent<GetTitleDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGetTitleNewsRequestEvent(PlayFabRequestEvent<GetTitleNewsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetTitleNewsResultEvent(PlayFabResultEvent<GetTitleNewsResult> value) { }

	[CompilerGenerated]
	public void add_OnGetTitlePublicKeyRequestEvent(PlayFabRequestEvent<GetTitlePublicKeyRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetTitlePublicKeyResultEvent(PlayFabResultEvent<GetTitlePublicKeyResult> value) { }

	[CompilerGenerated]
	public void add_OnGetTradeStatusRequestEvent(PlayFabRequestEvent<GetTradeStatusRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetTradeStatusResultEvent(PlayFabResultEvent<GetTradeStatusResponse> value) { }

	[CompilerGenerated]
	public void add_OnGetUserDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetUserDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGetUserInventoryRequestEvent(PlayFabRequestEvent<GetUserInventoryRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetUserInventoryResultEvent(PlayFabResultEvent<GetUserInventoryResult> value) { }

	[CompilerGenerated]
	public void add_OnGetUserPublisherDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetUserPublisherDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGetUserPublisherReadOnlyDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetUserPublisherReadOnlyDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGetUserReadOnlyDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnGetUserReadOnlyDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	[CompilerGenerated]
	public void add_OnGlobalErrorEvent(PlayFabErrorEvent value) { }

	[CompilerGenerated]
	public void add_OnGrantCharacterToUserRequestEvent(PlayFabRequestEvent<GrantCharacterToUserRequest> value) { }

	[CompilerGenerated]
	public void add_OnGrantCharacterToUserResultEvent(PlayFabResultEvent<GrantCharacterToUserResult> value) { }

	[CompilerGenerated]
	public void add_OnGroupsAcceptGroupApplicationRequestEvent(PlayFabRequestEvent<AcceptGroupApplicationRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsAcceptGroupApplicationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsAcceptGroupInvitationRequestEvent(PlayFabRequestEvent<AcceptGroupInvitationRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsAcceptGroupInvitationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsAddMembersRequestEvent(PlayFabRequestEvent<AddMembersRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsAddMembersResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsApplyToGroupRequestEvent(PlayFabRequestEvent<ApplyToGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsApplyToGroupResultEvent(PlayFabResultEvent<ApplyToGroupResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsBlockEntityRequestEvent(PlayFabRequestEvent<BlockEntityRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsBlockEntityResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsChangeMemberRoleRequestEvent(PlayFabRequestEvent<ChangeMemberRoleRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsChangeMemberRoleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsCreateGroupRequestEvent(PlayFabRequestEvent<CreateGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsCreateGroupResultEvent(PlayFabResultEvent<CreateGroupResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsCreateRoleRequestEvent(PlayFabRequestEvent<CreateGroupRoleRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsCreateRoleResultEvent(PlayFabResultEvent<CreateGroupRoleResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsDeleteGroupRequestEvent(PlayFabRequestEvent<DeleteGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsDeleteGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsDeleteRoleRequestEvent(PlayFabRequestEvent<DeleteRoleRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsDeleteRoleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsGetGroupRequestEvent(PlayFabRequestEvent<GetGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsGetGroupResultEvent(PlayFabResultEvent<GetGroupResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsInviteToGroupRequestEvent(PlayFabRequestEvent<InviteToGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsInviteToGroupResultEvent(PlayFabResultEvent<InviteToGroupResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsIsMemberRequestEvent(PlayFabRequestEvent<IsMemberRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsIsMemberResultEvent(PlayFabResultEvent<IsMemberResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListGroupApplicationsRequestEvent(PlayFabRequestEvent<ListGroupApplicationsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListGroupApplicationsResultEvent(PlayFabResultEvent<ListGroupApplicationsResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListGroupBlocksRequestEvent(PlayFabRequestEvent<ListGroupBlocksRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListGroupBlocksResultEvent(PlayFabResultEvent<ListGroupBlocksResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListGroupInvitationsRequestEvent(PlayFabRequestEvent<ListGroupInvitationsRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListGroupInvitationsResultEvent(PlayFabResultEvent<ListGroupInvitationsResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListGroupMembersRequestEvent(PlayFabRequestEvent<ListGroupMembersRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListGroupMembersResultEvent(PlayFabResultEvent<ListGroupMembersResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListMembershipOpportunitiesRequestEvent(PlayFabRequestEvent<ListMembershipOpportunitiesRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListMembershipOpportunitiesResultEvent(PlayFabResultEvent<ListMembershipOpportunitiesResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListMembershipRequestEvent(PlayFabRequestEvent<ListMembershipRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsListMembershipResultEvent(PlayFabResultEvent<ListMembershipResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsRemoveGroupApplicationRequestEvent(PlayFabRequestEvent<RemoveGroupApplicationRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsRemoveGroupApplicationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsRemoveGroupInvitationRequestEvent(PlayFabRequestEvent<RemoveGroupInvitationRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsRemoveGroupInvitationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsRemoveMembersRequestEvent(PlayFabRequestEvent<RemoveMembersRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsRemoveMembersResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsUnblockEntityRequestEvent(PlayFabRequestEvent<UnblockEntityRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsUnblockEntityResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsUpdateGroupRequestEvent(PlayFabRequestEvent<UpdateGroupRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsUpdateGroupResultEvent(PlayFabResultEvent<UpdateGroupResponse> value) { }

	[CompilerGenerated]
	public void add_OnGroupsUpdateRoleRequestEvent(PlayFabRequestEvent<UpdateGroupRoleRequest> value) { }

	[CompilerGenerated]
	public void add_OnGroupsUpdateRoleResultEvent(PlayFabResultEvent<UpdateGroupRoleResponse> value) { }

	[CompilerGenerated]
	public void add_OnInsightsGetDetailsRequestEvent(PlayFabRequestEvent<InsightsEmptyRequest> value) { }

	[CompilerGenerated]
	public void add_OnInsightsGetDetailsResultEvent(PlayFabResultEvent<InsightsGetDetailsResponse> value) { }

	[CompilerGenerated]
	public void add_OnInsightsGetLimitsRequestEvent(PlayFabRequestEvent<InsightsEmptyRequest> value) { }

	[CompilerGenerated]
	public void add_OnInsightsGetLimitsResultEvent(PlayFabResultEvent<InsightsGetLimitsResponse> value) { }

	[CompilerGenerated]
	public void add_OnInsightsGetOperationStatusRequestEvent(PlayFabRequestEvent<InsightsGetOperationStatusRequest> value) { }

	[CompilerGenerated]
	public void add_OnInsightsGetOperationStatusResultEvent(PlayFabResultEvent<InsightsGetOperationStatusResponse> value) { }

	[CompilerGenerated]
	public void add_OnInsightsGetPendingOperationsRequestEvent(PlayFabRequestEvent<InsightsGetPendingOperationsRequest> value) { }

	[CompilerGenerated]
	public void add_OnInsightsGetPendingOperationsResultEvent(PlayFabResultEvent<InsightsGetPendingOperationsResponse> value) { }

	[CompilerGenerated]
	public void add_OnInsightsSetPerformanceRequestEvent(PlayFabRequestEvent<InsightsSetPerformanceRequest> value) { }

	[CompilerGenerated]
	public void add_OnInsightsSetPerformanceResultEvent(PlayFabResultEvent<InsightsOperationResponse> value) { }

	[CompilerGenerated]
	public void add_OnInsightsSetStorageRetentionRequestEvent(PlayFabRequestEvent<InsightsSetStorageRetentionRequest> value) { }

	[CompilerGenerated]
	public void add_OnInsightsSetStorageRetentionResultEvent(PlayFabResultEvent<InsightsOperationResponse> value) { }

	[CompilerGenerated]
	public void add_OnLinkAndroidDeviceIDRequestEvent(PlayFabRequestEvent<LinkAndroidDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkAndroidDeviceIDResultEvent(PlayFabResultEvent<LinkAndroidDeviceIDResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkAppleRequestEvent(PlayFabRequestEvent<LinkAppleRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkAppleResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkCustomIDRequestEvent(PlayFabRequestEvent<LinkCustomIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkCustomIDResultEvent(PlayFabResultEvent<LinkCustomIDResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkFacebookAccountRequestEvent(PlayFabRequestEvent<LinkFacebookAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkFacebookAccountResultEvent(PlayFabResultEvent<LinkFacebookAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkFacebookInstantGamesIdResultEvent(PlayFabResultEvent<LinkFacebookInstantGamesIdResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkGameCenterAccountRequestEvent(PlayFabRequestEvent<LinkGameCenterAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkGameCenterAccountResultEvent(PlayFabResultEvent<LinkGameCenterAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkGoogleAccountRequestEvent(PlayFabRequestEvent<LinkGoogleAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkGoogleAccountResultEvent(PlayFabResultEvent<LinkGoogleAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkGooglePlayGamesServicesAccountRequestEvent(PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkGooglePlayGamesServicesAccountResultEvent(PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkIOSDeviceIDRequestEvent(PlayFabRequestEvent<LinkIOSDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkIOSDeviceIDResultEvent(PlayFabResultEvent<LinkIOSDeviceIDResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkKongregateRequestEvent(PlayFabRequestEvent<LinkKongregateAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkKongregateResultEvent(PlayFabResultEvent<LinkKongregateAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkNintendoServiceAccountRequestEvent(PlayFabRequestEvent<LinkNintendoServiceAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkNintendoServiceAccountResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkNintendoSwitchDeviceIdResultEvent(PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkOpenIdConnectRequestEvent(PlayFabRequestEvent<LinkOpenIdConnectRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkOpenIdConnectResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkPSNAccountRequestEvent(PlayFabRequestEvent<LinkPSNAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkPSNAccountResultEvent(PlayFabResultEvent<LinkPSNAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkSteamAccountRequestEvent(PlayFabRequestEvent<LinkSteamAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkSteamAccountResultEvent(PlayFabResultEvent<LinkSteamAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkTwitchRequestEvent(PlayFabRequestEvent<LinkTwitchAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkTwitchResultEvent(PlayFabResultEvent<LinkTwitchAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLinkXboxAccountRequestEvent(PlayFabRequestEvent<LinkXboxAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLinkXboxAccountResultEvent(PlayFabResultEvent<LinkXboxAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnLocalizationGetLanguageListRequestEvent(PlayFabRequestEvent<GetLanguageListRequest> value) { }

	[CompilerGenerated]
	public void add_OnLocalizationGetLanguageListResultEvent(PlayFabResultEvent<GetLanguageListResponse> value) { }

	[CompilerGenerated]
	public void add_OnLoginResultEvent(PlayFabResultEvent<LoginResult> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithAndroidDeviceIDRequestEvent(PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithAppleRequestEvent(PlayFabRequestEvent<LoginWithAppleRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithCustomIDRequestEvent(PlayFabRequestEvent<LoginWithCustomIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithEmailAddressRequestEvent(PlayFabRequestEvent<LoginWithEmailAddressRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithFacebookRequestEvent(PlayFabRequestEvent<LoginWithFacebookRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithGameCenterRequestEvent(PlayFabRequestEvent<LoginWithGameCenterRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithGoogleAccountRequestEvent(PlayFabRequestEvent<LoginWithGoogleAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithGooglePlayGamesServicesRequestEvent(PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithIOSDeviceIDRequestEvent(PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithKongregateRequestEvent(PlayFabRequestEvent<LoginWithKongregateRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithNintendoServiceAccountRequestEvent(PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithOpenIdConnectRequestEvent(PlayFabRequestEvent<LoginWithOpenIdConnectRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithPlayFabRequestEvent(PlayFabRequestEvent<LoginWithPlayFabRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithPSNRequestEvent(PlayFabRequestEvent<LoginWithPSNRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithSteamRequestEvent(PlayFabRequestEvent<LoginWithSteamRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithTwitchRequestEvent(PlayFabRequestEvent<LoginWithTwitchRequest> value) { }

	[CompilerGenerated]
	public void add_OnLoginWithXboxRequestEvent(PlayFabRequestEvent<LoginWithXboxRequest> value) { }

	[CompilerGenerated]
	public void add_OnMatchmakeRequestEvent(PlayFabRequestEvent<MatchmakeRequest> value) { }

	[CompilerGenerated]
	public void add_OnMatchmakeResultEvent(PlayFabResultEvent<MatchmakeResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent(PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent(PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent(PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent(PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCancelMatchmakingTicketRequestEvent(PlayFabRequestEvent<CancelMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCancelMatchmakingTicketResultEvent(PlayFabResultEvent<CancelMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCancelServerBackfillTicketRequestEvent(PlayFabRequestEvent<CancelServerBackfillTicketRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCancelServerBackfillTicketResultEvent(PlayFabResultEvent<CancelServerBackfillTicketResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateBuildAliasRequestEvent(PlayFabRequestEvent<CreateBuildAliasRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateBuildWithCustomContainerRequestEvent(PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateBuildWithCustomContainerResultEvent(PlayFabResultEvent<CreateBuildWithCustomContainerResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateBuildWithManagedContainerRequestEvent(PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateBuildWithManagedContainerResultEvent(PlayFabResultEvent<CreateBuildWithManagedContainerResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent(PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateBuildWithProcessBasedServerResultEvent(PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateLobbyRequestEvent(PlayFabRequestEvent<CreateLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateLobbyResultEvent(PlayFabResultEvent<CreateLobbyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateMatchmakingTicketRequestEvent(PlayFabRequestEvent<CreateMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateMatchmakingTicketResultEvent(PlayFabResultEvent<CreateMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateRemoteUserRequestEvent(PlayFabRequestEvent<CreateRemoteUserRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateRemoteUserResultEvent(PlayFabResultEvent<CreateRemoteUserResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateServerBackfillTicketRequestEvent(PlayFabRequestEvent<CreateServerBackfillTicketRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateServerBackfillTicketResultEvent(PlayFabResultEvent<CreateServerBackfillTicketResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateServerMatchmakingTicketRequestEvent(PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateServerMatchmakingTicketResultEvent(PlayFabResultEvent<CreateMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent(PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent(PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteAssetRequestEvent(PlayFabRequestEvent<DeleteAssetRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteAssetResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteBuildAliasRequestEvent(PlayFabRequestEvent<DeleteBuildAliasRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteBuildAliasResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteBuildRegionRequestEvent(PlayFabRequestEvent<DeleteBuildRegionRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteBuildRegionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteBuildRequestEvent(PlayFabRequestEvent<DeleteBuildRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteBuildResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteCertificateRequestEvent(PlayFabRequestEvent<DeleteCertificateRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteCertificateResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteContainerImageRepositoryRequestEvent(PlayFabRequestEvent<DeleteContainerImageRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteContainerImageRepositoryResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteLobbyRequestEvent(PlayFabRequestEvent<DeleteLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteRemoteUserRequestEvent(PlayFabRequestEvent<DeleteRemoteUserRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerDeleteRemoteUserResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerEnableMultiplayerServersForTitleRequestEvent(PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerEnableMultiplayerServersForTitleResultEvent(PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerFindFriendLobbiesRequestEvent(PlayFabRequestEvent<FindFriendLobbiesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerFindFriendLobbiesResultEvent(PlayFabResultEvent<FindFriendLobbiesResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerFindLobbiesRequestEvent(PlayFabRequestEvent<FindLobbiesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerFindLobbiesResultEvent(PlayFabResultEvent<FindLobbiesResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetAssetDownloadUrlRequestEvent(PlayFabRequestEvent<GetAssetDownloadUrlRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetAssetDownloadUrlResultEvent(PlayFabResultEvent<GetAssetDownloadUrlResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetAssetUploadUrlRequestEvent(PlayFabRequestEvent<GetAssetUploadUrlRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetAssetUploadUrlResultEvent(PlayFabResultEvent<GetAssetUploadUrlResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetBuildAliasRequestEvent(PlayFabRequestEvent<GetBuildAliasRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetBuildRequestEvent(PlayFabRequestEvent<GetBuildRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetBuildResultEvent(PlayFabResultEvent<GetBuildResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetContainerRegistryCredentialsRequestEvent(PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetContainerRegistryCredentialsResultEvent(PlayFabResultEvent<GetContainerRegistryCredentialsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetLobbyRequestEvent(PlayFabRequestEvent<GetLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetLobbyResultEvent(PlayFabResultEvent<GetLobbyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMatchmakingQueueRequestEvent(PlayFabRequestEvent<GetMatchmakingQueueRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMatchmakingQueueResultEvent(PlayFabResultEvent<GetMatchmakingQueueResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMatchmakingTicketRequestEvent(PlayFabRequestEvent<GetMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMatchmakingTicketResultEvent(PlayFabResultEvent<GetMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMatchRequestEvent(PlayFabRequestEvent<GetMatchRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMatchResultEvent(PlayFabResultEvent<GetMatchResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMultiplayerServerDetailsRequestEvent(PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMultiplayerServerDetailsResultEvent(PlayFabResultEvent<GetMultiplayerServerDetailsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMultiplayerServerLogsRequestEvent(PlayFabRequestEvent<GetMultiplayerServerLogsRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMultiplayerServerLogsResultEvent(PlayFabResultEvent<GetMultiplayerServerLogsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent(PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent(PlayFabResultEvent<GetMultiplayerServerLogsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetQueueStatisticsRequestEvent(PlayFabRequestEvent<GetQueueStatisticsRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetQueueStatisticsResultEvent(PlayFabResultEvent<GetQueueStatisticsResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetRemoteLoginEndpointRequestEvent(PlayFabRequestEvent<GetRemoteLoginEndpointRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetRemoteLoginEndpointResultEvent(PlayFabResultEvent<GetRemoteLoginEndpointResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetServerBackfillTicketRequestEvent(PlayFabRequestEvent<GetServerBackfillTicketRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetServerBackfillTicketResultEvent(PlayFabResultEvent<GetServerBackfillTicketResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent(PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent(PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent(PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent(PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent(PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent(PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerInviteToLobbyRequestEvent(PlayFabRequestEvent<InviteToLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerInviteToLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerJoinArrangedLobbyRequestEvent(PlayFabRequestEvent<JoinArrangedLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerJoinArrangedLobbyResultEvent(PlayFabResultEvent<JoinLobbyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerJoinLobbyRequestEvent(PlayFabRequestEvent<JoinLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerJoinLobbyResultEvent(PlayFabResultEvent<JoinLobbyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerJoinMatchmakingTicketRequestEvent(PlayFabRequestEvent<JoinMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerJoinMatchmakingTicketResultEvent(PlayFabResultEvent<JoinMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerLeaveLobbyRequestEvent(PlayFabRequestEvent<LeaveLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerLeaveLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListArchivedMultiplayerServersRequestEvent(PlayFabRequestEvent<ListMultiplayerServersRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListArchivedMultiplayerServersResultEvent(PlayFabResultEvent<ListMultiplayerServersResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListAssetSummariesRequestEvent(PlayFabRequestEvent<ListAssetSummariesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListAssetSummariesResultEvent(PlayFabResultEvent<ListAssetSummariesResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListBuildAliasesRequestEvent(PlayFabRequestEvent<ListBuildAliasesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListBuildAliasesResultEvent(PlayFabResultEvent<ListBuildAliasesResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListBuildSummariesV2RequestEvent(PlayFabRequestEvent<ListBuildSummariesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListBuildSummariesV2ResultEvent(PlayFabResultEvent<ListBuildSummariesResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListCertificateSummariesRequestEvent(PlayFabRequestEvent<ListCertificateSummariesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListCertificateSummariesResultEvent(PlayFabResultEvent<ListCertificateSummariesResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListContainerImagesRequestEvent(PlayFabRequestEvent<ListContainerImagesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListContainerImagesResultEvent(PlayFabResultEvent<ListContainerImagesResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListContainerImageTagsRequestEvent(PlayFabRequestEvent<ListContainerImageTagsRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListContainerImageTagsResultEvent(PlayFabResultEvent<ListContainerImageTagsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListMatchmakingQueuesRequestEvent(PlayFabRequestEvent<ListMatchmakingQueuesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListMatchmakingQueuesResultEvent(PlayFabResultEvent<ListMatchmakingQueuesResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent(PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListMatchmakingTicketsForPlayerResultEvent(PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListMultiplayerServersRequestEvent(PlayFabRequestEvent<ListMultiplayerServersRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListMultiplayerServersResultEvent(PlayFabResultEvent<ListMultiplayerServersResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListPartyQosServersRequestEvent(PlayFabRequestEvent<ListPartyQosServersRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListPartyQosServersResultEvent(PlayFabResultEvent<ListPartyQosServersResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListQosServersForTitleRequestEvent(PlayFabRequestEvent<ListQosServersForTitleRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListQosServersForTitleResultEvent(PlayFabResultEvent<ListQosServersForTitleResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent(PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListServerBackfillTicketsForPlayerResultEvent(PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent(PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent(PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListVirtualMachineSummariesRequestEvent(PlayFabRequestEvent<ListVirtualMachineSummariesRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerListVirtualMachineSummariesResultEvent(PlayFabResultEvent<ListVirtualMachineSummariesResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerRemoveMatchmakingQueueRequestEvent(PlayFabRequestEvent<RemoveMatchmakingQueueRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerRemoveMatchmakingQueueResultEvent(PlayFabResultEvent<RemoveMatchmakingQueueResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerRemoveMemberRequestEvent(PlayFabRequestEvent<RemoveMemberFromLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerRemoveMemberResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerRequestMultiplayerServerRequestEvent(PlayFabRequestEvent<RequestMultiplayerServerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerRequestMultiplayerServerResultEvent(PlayFabResultEvent<RequestMultiplayerServerResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent(PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerRolloverContainerRegistryCredentialsResultEvent(PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerSetMatchmakingQueueRequestEvent(PlayFabRequestEvent<SetMatchmakingQueueRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerSetMatchmakingQueueResultEvent(PlayFabResultEvent<SetMatchmakingQueueResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerShutdownMultiplayerServerRequestEvent(PlayFabRequestEvent<ShutdownMultiplayerServerRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerShutdownMultiplayerServerResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerSubscribeToLobbyResourceRequestEvent(PlayFabRequestEvent<SubscribeToLobbyResourceRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerSubscribeToLobbyResourceResultEvent(PlayFabResultEvent<SubscribeToLobbyResourceResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerSubscribeToMatchmakingResourceRequestEvent(PlayFabRequestEvent<SubscribeToMatchResourceRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerSubscribeToMatchmakingResourceResultEvent(PlayFabResultEvent<SubscribeToMatchResourceResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent(PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUnsubscribeFromLobbyResourceResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent(PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent(PlayFabResultEvent<UnsubscribeFromMatchResourceResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUntagContainerImageRequestEvent(PlayFabRequestEvent<UntagContainerImageRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUntagContainerImageResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateBuildAliasRequestEvent(PlayFabRequestEvent<UpdateBuildAliasRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateBuildNameRequestEvent(PlayFabRequestEvent<UpdateBuildNameRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateBuildNameResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateBuildRegionRequestEvent(PlayFabRequestEvent<UpdateBuildRegionRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateBuildRegionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateBuildRegionsRequestEvent(PlayFabRequestEvent<UpdateBuildRegionsRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateBuildRegionsResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateLobbyRequestEvent(PlayFabRequestEvent<UpdateLobbyRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUpdateLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUploadCertificateRequestEvent(PlayFabRequestEvent<UploadCertificateRequest> value) { }

	[CompilerGenerated]
	public void add_OnMultiplayerUploadCertificateResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnOpenTradeRequestEvent(PlayFabRequestEvent<OpenTradeRequest> value) { }

	[CompilerGenerated]
	public void add_OnOpenTradeResultEvent(PlayFabResultEvent<OpenTradeResponse> value) { }

	[CompilerGenerated]
	public void add_OnPayForPurchaseRequestEvent(PlayFabRequestEvent<PayForPurchaseRequest> value) { }

	[CompilerGenerated]
	public void add_OnPayForPurchaseResultEvent(PlayFabResultEvent<PayForPurchaseResult> value) { }

	[CompilerGenerated]
	public void add_OnProfilesGetGlobalPolicyRequestEvent(PlayFabRequestEvent<GetGlobalPolicyRequest> value) { }

	[CompilerGenerated]
	public void add_OnProfilesGetGlobalPolicyResultEvent(PlayFabResultEvent<GetGlobalPolicyResponse> value) { }

	[CompilerGenerated]
	public void add_OnProfilesGetProfileRequestEvent(PlayFabRequestEvent<GetEntityProfileRequest> value) { }

	[CompilerGenerated]
	public void add_OnProfilesGetProfileResultEvent(PlayFabResultEvent<GetEntityProfileResponse> value) { }

	[CompilerGenerated]
	public void add_OnProfilesGetProfilesRequestEvent(PlayFabRequestEvent<GetEntityProfilesRequest> value) { }

	[CompilerGenerated]
	public void add_OnProfilesGetProfilesResultEvent(PlayFabResultEvent<GetEntityProfilesResponse> value) { }

	[CompilerGenerated]
	public void add_OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent(PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> value) { }

	[CompilerGenerated]
	public void add_OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent(PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> value) { }

	[CompilerGenerated]
	public void add_OnProfilesSetGlobalPolicyRequestEvent(PlayFabRequestEvent<SetGlobalPolicyRequest> value) { }

	[CompilerGenerated]
	public void add_OnProfilesSetGlobalPolicyResultEvent(PlayFabResultEvent<SetGlobalPolicyResponse> value) { }

	[CompilerGenerated]
	public void add_OnProfilesSetProfileLanguageRequestEvent(PlayFabRequestEvent<SetProfileLanguageRequest> value) { }

	[CompilerGenerated]
	public void add_OnProfilesSetProfileLanguageResultEvent(PlayFabResultEvent<SetProfileLanguageResponse> value) { }

	[CompilerGenerated]
	public void add_OnProfilesSetProfilePolicyRequestEvent(PlayFabRequestEvent<SetEntityProfilePolicyRequest> value) { }

	[CompilerGenerated]
	public void add_OnProfilesSetProfilePolicyResultEvent(PlayFabResultEvent<SetEntityProfilePolicyResponse> value) { }

	[CompilerGenerated]
	public void add_OnPurchaseItemRequestEvent(PlayFabRequestEvent<PurchaseItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnPurchaseItemResultEvent(PlayFabResultEvent<PurchaseItemResult> value) { }

	[CompilerGenerated]
	public void add_OnRedeemCouponRequestEvent(PlayFabRequestEvent<RedeemCouponRequest> value) { }

	[CompilerGenerated]
	public void add_OnRedeemCouponResultEvent(PlayFabResultEvent<RedeemCouponResult> value) { }

	[CompilerGenerated]
	public void add_OnRefreshPSNAuthTokenRequestEvent(PlayFabRequestEvent<RefreshPSNAuthTokenRequest> value) { }

	[CompilerGenerated]
	public void add_OnRefreshPSNAuthTokenResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnRegisterForIOSPushNotificationRequestEvent(PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> value) { }

	[CompilerGenerated]
	public void add_OnRegisterForIOSPushNotificationResultEvent(PlayFabResultEvent<RegisterForIOSPushNotificationResult> value) { }

	[CompilerGenerated]
	public void add_OnRegisterPlayFabUserRequestEvent(PlayFabRequestEvent<RegisterPlayFabUserRequest> value) { }

	[CompilerGenerated]
	public void add_OnRegisterPlayFabUserResultEvent(PlayFabResultEvent<RegisterPlayFabUserResult> value) { }

	[CompilerGenerated]
	public void add_OnRemoveContactEmailRequestEvent(PlayFabRequestEvent<RemoveContactEmailRequest> value) { }

	[CompilerGenerated]
	public void add_OnRemoveContactEmailResultEvent(PlayFabResultEvent<RemoveContactEmailResult> value) { }

	[CompilerGenerated]
	public void add_OnRemoveFriendRequestEvent(PlayFabRequestEvent<RemoveFriendRequest> value) { }

	[CompilerGenerated]
	public void add_OnRemoveFriendResultEvent(PlayFabResultEvent<RemoveFriendResult> value) { }

	[CompilerGenerated]
	public void add_OnRemoveGenericIDRequestEvent(PlayFabRequestEvent<RemoveGenericIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnRemoveGenericIDResultEvent(PlayFabResultEvent<RemoveGenericIDResult> value) { }

	[CompilerGenerated]
	public void add_OnRemoveSharedGroupMembersRequestEvent(PlayFabRequestEvent<RemoveSharedGroupMembersRequest> value) { }

	[CompilerGenerated]
	public void add_OnRemoveSharedGroupMembersResultEvent(PlayFabResultEvent<RemoveSharedGroupMembersResult> value) { }

	[CompilerGenerated]
	public void add_OnReportAdActivityRequestEvent(PlayFabRequestEvent<ReportAdActivityRequest> value) { }

	[CompilerGenerated]
	public void add_OnReportAdActivityResultEvent(PlayFabResultEvent<ReportAdActivityResult> value) { }

	[CompilerGenerated]
	public void add_OnReportDeviceInfoRequestEvent(PlayFabRequestEvent<DeviceInfoRequest> value) { }

	[CompilerGenerated]
	public void add_OnReportDeviceInfoResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnReportPlayerRequestEvent(PlayFabRequestEvent<ReportPlayerClientRequest> value) { }

	[CompilerGenerated]
	public void add_OnReportPlayerResultEvent(PlayFabResultEvent<ReportPlayerClientResult> value) { }

	[CompilerGenerated]
	public void add_OnRestoreIOSPurchasesRequestEvent(PlayFabRequestEvent<RestoreIOSPurchasesRequest> value) { }

	[CompilerGenerated]
	public void add_OnRestoreIOSPurchasesResultEvent(PlayFabResultEvent<RestoreIOSPurchasesResult> value) { }

	[CompilerGenerated]
	public void add_OnRewardAdActivityRequestEvent(PlayFabRequestEvent<RewardAdActivityRequest> value) { }

	[CompilerGenerated]
	public void add_OnRewardAdActivityResultEvent(PlayFabResultEvent<RewardAdActivityResult> value) { }

	[CompilerGenerated]
	public void add_OnSendAccountRecoveryEmailRequestEvent(PlayFabRequestEvent<SendAccountRecoveryEmailRequest> value) { }

	[CompilerGenerated]
	public void add_OnSendAccountRecoveryEmailResultEvent(PlayFabResultEvent<SendAccountRecoveryEmailResult> value) { }

	[CompilerGenerated]
	public void add_OnSetFriendTagsRequestEvent(PlayFabRequestEvent<SetFriendTagsRequest> value) { }

	[CompilerGenerated]
	public void add_OnSetFriendTagsResultEvent(PlayFabResultEvent<SetFriendTagsResult> value) { }

	[CompilerGenerated]
	public void add_OnSetPlayerSecretRequestEvent(PlayFabRequestEvent<SetPlayerSecretRequest> value) { }

	[CompilerGenerated]
	public void add_OnSetPlayerSecretResultEvent(PlayFabResultEvent<SetPlayerSecretResult> value) { }

	[CompilerGenerated]
	public void add_OnStartPurchaseRequestEvent(PlayFabRequestEvent<StartPurchaseRequest> value) { }

	[CompilerGenerated]
	public void add_OnStartPurchaseResultEvent(PlayFabResultEvent<StartPurchaseResult> value) { }

	[CompilerGenerated]
	public void add_OnSubtractUserVirtualCurrencyRequestEvent(PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> value) { }

	[CompilerGenerated]
	public void add_OnSubtractUserVirtualCurrencyResultEvent(PlayFabResultEvent<ModifyUserVirtualCurrencyResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkAndroidDeviceIDRequestEvent(PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkAndroidDeviceIDResultEvent(PlayFabResultEvent<UnlinkAndroidDeviceIDResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkAppleRequestEvent(PlayFabRequestEvent<UnlinkAppleRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkAppleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkCustomIDRequestEvent(PlayFabRequestEvent<UnlinkCustomIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkCustomIDResultEvent(PlayFabResultEvent<UnlinkCustomIDResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkFacebookAccountRequestEvent(PlayFabRequestEvent<UnlinkFacebookAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkFacebookAccountResultEvent(PlayFabResultEvent<UnlinkFacebookAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkFacebookInstantGamesIdResultEvent(PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkGameCenterAccountRequestEvent(PlayFabRequestEvent<UnlinkGameCenterAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkGameCenterAccountResultEvent(PlayFabResultEvent<UnlinkGameCenterAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkGoogleAccountRequestEvent(PlayFabRequestEvent<UnlinkGoogleAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkGoogleAccountResultEvent(PlayFabResultEvent<UnlinkGoogleAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkGooglePlayGamesServicesAccountRequestEvent(PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkGooglePlayGamesServicesAccountResultEvent(PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkIOSDeviceIDRequestEvent(PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkIOSDeviceIDResultEvent(PlayFabResultEvent<UnlinkIOSDeviceIDResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkKongregateRequestEvent(PlayFabRequestEvent<UnlinkKongregateAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkKongregateResultEvent(PlayFabResultEvent<UnlinkKongregateAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkNintendoServiceAccountRequestEvent(PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkNintendoServiceAccountResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkNintendoSwitchDeviceIdResultEvent(PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkOpenIdConnectRequestEvent(PlayFabRequestEvent<UnlinkOpenIdConnectRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkOpenIdConnectResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkPSNAccountRequestEvent(PlayFabRequestEvent<UnlinkPSNAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkPSNAccountResultEvent(PlayFabResultEvent<UnlinkPSNAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkSteamAccountRequestEvent(PlayFabRequestEvent<UnlinkSteamAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkSteamAccountResultEvent(PlayFabResultEvent<UnlinkSteamAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkTwitchRequestEvent(PlayFabRequestEvent<UnlinkTwitchAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkTwitchResultEvent(PlayFabResultEvent<UnlinkTwitchAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkXboxAccountRequestEvent(PlayFabRequestEvent<UnlinkXboxAccountRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlinkXboxAccountResultEvent(PlayFabResultEvent<UnlinkXboxAccountResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlockContainerInstanceRequestEvent(PlayFabRequestEvent<UnlockContainerInstanceRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlockContainerInstanceResultEvent(PlayFabResultEvent<UnlockContainerItemResult> value) { }

	[CompilerGenerated]
	public void add_OnUnlockContainerItemRequestEvent(PlayFabRequestEvent<UnlockContainerItemRequest> value) { }

	[CompilerGenerated]
	public void add_OnUnlockContainerItemResultEvent(PlayFabResultEvent<UnlockContainerItemResult> value) { }

	[CompilerGenerated]
	public void add_OnUpdateAvatarUrlRequestEvent(PlayFabRequestEvent<UpdateAvatarUrlRequest> value) { }

	[CompilerGenerated]
	public void add_OnUpdateAvatarUrlResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void add_OnUpdateCharacterDataRequestEvent(PlayFabRequestEvent<UpdateCharacterDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnUpdateCharacterDataResultEvent(PlayFabResultEvent<UpdateCharacterDataResult> value) { }

	[CompilerGenerated]
	public void add_OnUpdateCharacterStatisticsRequestEvent(PlayFabRequestEvent<UpdateCharacterStatisticsRequest> value) { }

	[CompilerGenerated]
	public void add_OnUpdateCharacterStatisticsResultEvent(PlayFabResultEvent<UpdateCharacterStatisticsResult> value) { }

	[CompilerGenerated]
	public void add_OnUpdatePlayerStatisticsRequestEvent(PlayFabRequestEvent<UpdatePlayerStatisticsRequest> value) { }

	[CompilerGenerated]
	public void add_OnUpdatePlayerStatisticsResultEvent(PlayFabResultEvent<UpdatePlayerStatisticsResult> value) { }

	[CompilerGenerated]
	public void add_OnUpdateSharedGroupDataRequestEvent(PlayFabRequestEvent<UpdateSharedGroupDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnUpdateSharedGroupDataResultEvent(PlayFabResultEvent<UpdateSharedGroupDataResult> value) { }

	[CompilerGenerated]
	public void add_OnUpdateUserDataRequestEvent(PlayFabRequestEvent<UpdateUserDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnUpdateUserDataResultEvent(PlayFabResultEvent<UpdateUserDataResult> value) { }

	[CompilerGenerated]
	public void add_OnUpdateUserPublisherDataRequestEvent(PlayFabRequestEvent<UpdateUserDataRequest> value) { }

	[CompilerGenerated]
	public void add_OnUpdateUserPublisherDataResultEvent(PlayFabResultEvent<UpdateUserDataResult> value) { }

	[CompilerGenerated]
	public void add_OnUpdateUserTitleDisplayNameRequestEvent(PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> value) { }

	[CompilerGenerated]
	public void add_OnUpdateUserTitleDisplayNameResultEvent(PlayFabResultEvent<UpdateUserTitleDisplayNameResult> value) { }

	[CompilerGenerated]
	public void add_OnValidateAmazonIAPReceiptRequestEvent(PlayFabRequestEvent<ValidateAmazonReceiptRequest> value) { }

	[CompilerGenerated]
	public void add_OnValidateAmazonIAPReceiptResultEvent(PlayFabResultEvent<ValidateAmazonReceiptResult> value) { }

	[CompilerGenerated]
	public void add_OnValidateGooglePlayPurchaseRequestEvent(PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> value) { }

	[CompilerGenerated]
	public void add_OnValidateGooglePlayPurchaseResultEvent(PlayFabResultEvent<ValidateGooglePlayPurchaseResult> value) { }

	[CompilerGenerated]
	public void add_OnValidateIOSReceiptRequestEvent(PlayFabRequestEvent<ValidateIOSReceiptRequest> value) { }

	[CompilerGenerated]
	public void add_OnValidateIOSReceiptResultEvent(PlayFabResultEvent<ValidateIOSReceiptResult> value) { }

	[CompilerGenerated]
	public void add_OnValidateWindowsStoreReceiptRequestEvent(PlayFabRequestEvent<ValidateWindowsReceiptRequest> value) { }

	[CompilerGenerated]
	public void add_OnValidateWindowsStoreReceiptResultEvent(PlayFabResultEvent<ValidateWindowsReceiptResult> value) { }

	[CompilerGenerated]
	public void add_OnWriteCharacterEventRequestEvent(PlayFabRequestEvent<WriteClientCharacterEventRequest> value) { }

	[CompilerGenerated]
	public void add_OnWriteCharacterEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	[CompilerGenerated]
	public void add_OnWritePlayerEventRequestEvent(PlayFabRequestEvent<WriteClientPlayerEventRequest> value) { }

	[CompilerGenerated]
	public void add_OnWritePlayerEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	[CompilerGenerated]
	public void add_OnWriteTitleEventRequestEvent(PlayFabRequestEvent<WriteTitleEventRequest> value) { }

	[CompilerGenerated]
	public void add_OnWriteTitleEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	public static PlayFabEvents Init() { }

	private void OnProcessingErrorEvent(PlayFabRequestCommon request, PlayFabError error) { }

	private void OnProcessingEvent(ApiProcessingEventArgs e) { }

	[CompilerGenerated]
	public void remove_OnAcceptTradeRequestEvent(PlayFabRequestEvent<AcceptTradeRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAcceptTradeResultEvent(PlayFabResultEvent<AcceptTradeResponse> value) { }

	[CompilerGenerated]
	public void remove_OnAddFriendRequestEvent(PlayFabRequestEvent<AddFriendRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAddFriendResultEvent(PlayFabResultEvent<AddFriendResult> value) { }

	[CompilerGenerated]
	public void remove_OnAddGenericIDRequestEvent(PlayFabRequestEvent<AddGenericIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAddGenericIDResultEvent(PlayFabResultEvent<AddGenericIDResult> value) { }

	[CompilerGenerated]
	public void remove_OnAddOrUpdateContactEmailRequestEvent(PlayFabRequestEvent<AddOrUpdateContactEmailRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAddOrUpdateContactEmailResultEvent(PlayFabResultEvent<AddOrUpdateContactEmailResult> value) { }

	[CompilerGenerated]
	public void remove_OnAddSharedGroupMembersRequestEvent(PlayFabRequestEvent<AddSharedGroupMembersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAddSharedGroupMembersResultEvent(PlayFabResultEvent<AddSharedGroupMembersResult> value) { }

	[CompilerGenerated]
	public void remove_OnAddUsernamePasswordRequestEvent(PlayFabRequestEvent<AddUsernamePasswordRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAddUsernamePasswordResultEvent(PlayFabResultEvent<AddUsernamePasswordResult> value) { }

	[CompilerGenerated]
	public void remove_OnAddUserVirtualCurrencyRequestEvent(PlayFabRequestEvent<AddUserVirtualCurrencyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAddUserVirtualCurrencyResultEvent(PlayFabResultEvent<ModifyUserVirtualCurrencyResult> value) { }

	[CompilerGenerated]
	public void remove_OnAndroidDevicePushNotificationRegistrationRequestEvent(PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAndroidDevicePushNotificationRegistrationResultEvent(PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> value) { }

	[CompilerGenerated]
	public void remove_OnAttributeInstallRequestEvent(PlayFabRequestEvent<AttributeInstallRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAttributeInstallResultEvent(PlayFabResultEvent<AttributeInstallResult> value) { }

	[CompilerGenerated]
	public void remove_OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent(PlayFabRequestEvent<AuthenticateCustomIdRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent(PlayFabResultEvent<AuthenticateCustomIdResult> value) { }

	[CompilerGenerated]
	public void remove_OnAuthenticationDeleteRequestEvent(PlayFabRequestEvent<DeleteRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAuthenticationDeleteResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnAuthenticationGetEntityTokenRequestEvent(PlayFabRequestEvent<GetEntityTokenRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAuthenticationGetEntityTokenResultEvent(PlayFabResultEvent<GetEntityTokenResponse> value) { }

	[CompilerGenerated]
	public void remove_OnAuthenticationValidateEntityTokenRequestEvent(PlayFabRequestEvent<ValidateEntityTokenRequest> value) { }

	[CompilerGenerated]
	public void remove_OnAuthenticationValidateEntityTokenResultEvent(PlayFabResultEvent<ValidateEntityTokenResponse> value) { }

	[CompilerGenerated]
	public void remove_OnCancelTradeRequestEvent(PlayFabRequestEvent<CancelTradeRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCancelTradeResultEvent(PlayFabResultEvent<CancelTradeResponse> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptExecuteEntityCloudScriptRequestEvent(PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptExecuteEntityCloudScriptResultEvent(PlayFabResultEvent<ExecuteCloudScriptResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptExecuteFunctionRequestEvent(PlayFabRequestEvent<ExecuteFunctionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptExecuteFunctionResultEvent(PlayFabResultEvent<ExecuteFunctionResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptGetFunctionRequestEvent(PlayFabRequestEvent<GetFunctionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptGetFunctionResultEvent(PlayFabResultEvent<GetFunctionResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptListFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptListFunctionsResultEvent(PlayFabResultEvent<ListFunctionsResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptListHttpFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptListHttpFunctionsResultEvent(PlayFabResultEvent<ListHttpFunctionsResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptListQueuedFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptListQueuedFunctionsResultEvent(PlayFabResultEvent<ListQueuedFunctionsResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent(PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent(PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent(PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent(PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptPostFunctionResultForScheduledTaskResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptRegisterHttpFunctionRequestEvent(PlayFabRequestEvent<RegisterHttpFunctionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptRegisterHttpFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptRegisterQueuedFunctionRequestEvent(PlayFabRequestEvent<RegisterQueuedFunctionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptRegisterQueuedFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptUnregisterFunctionRequestEvent(PlayFabRequestEvent<UnregisterFunctionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCloudScriptUnregisterFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnConfirmPurchaseRequestEvent(PlayFabRequestEvent<ConfirmPurchaseRequest> value) { }

	[CompilerGenerated]
	public void remove_OnConfirmPurchaseResultEvent(PlayFabResultEvent<ConfirmPurchaseResult> value) { }

	[CompilerGenerated]
	public void remove_OnConsumeItemRequestEvent(PlayFabRequestEvent<ConsumeItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnConsumeItemResultEvent(PlayFabResultEvent<ConsumeItemResult> value) { }

	[CompilerGenerated]
	public void remove_OnConsumeMicrosoftStoreEntitlementsRequestEvent(PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnConsumeMicrosoftStoreEntitlementsResultEvent(PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnConsumePS5EntitlementsRequestEvent(PlayFabRequestEvent<ConsumePS5EntitlementsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnConsumePS5EntitlementsResultEvent(PlayFabResultEvent<ConsumePS5EntitlementsResult> value) { }

	[CompilerGenerated]
	public void remove_OnConsumePSNEntitlementsRequestEvent(PlayFabRequestEvent<ConsumePSNEntitlementsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnConsumePSNEntitlementsResultEvent(PlayFabResultEvent<ConsumePSNEntitlementsResult> value) { }

	[CompilerGenerated]
	public void remove_OnConsumeXboxEntitlementsRequestEvent(PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnConsumeXboxEntitlementsResultEvent(PlayFabResultEvent<ConsumeXboxEntitlementsResult> value) { }

	[CompilerGenerated]
	public void remove_OnCreateSharedGroupRequestEvent(PlayFabRequestEvent<CreateSharedGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnCreateSharedGroupResultEvent(PlayFabResultEvent<CreateSharedGroupResult> value) { }

	[CompilerGenerated]
	public void remove_OnDataAbortFileUploadsRequestEvent(PlayFabRequestEvent<AbortFileUploadsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnDataAbortFileUploadsResultEvent(PlayFabResultEvent<AbortFileUploadsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnDataDeleteFilesRequestEvent(PlayFabRequestEvent<DeleteFilesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnDataDeleteFilesResultEvent(PlayFabResultEvent<DeleteFilesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnDataFinalizeFileUploadsRequestEvent(PlayFabRequestEvent<FinalizeFileUploadsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnDataFinalizeFileUploadsResultEvent(PlayFabResultEvent<FinalizeFileUploadsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnDataGetFilesRequestEvent(PlayFabRequestEvent<GetFilesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnDataGetFilesResultEvent(PlayFabResultEvent<GetFilesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnDataGetObjectsRequestEvent(PlayFabRequestEvent<GetObjectsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnDataGetObjectsResultEvent(PlayFabResultEvent<GetObjectsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnDataInitiateFileUploadsRequestEvent(PlayFabRequestEvent<InitiateFileUploadsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnDataInitiateFileUploadsResultEvent(PlayFabResultEvent<InitiateFileUploadsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnDataSetObjectsRequestEvent(PlayFabRequestEvent<SetObjectsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnDataSetObjectsResultEvent(PlayFabResultEvent<SetObjectsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyAddInventoryItemsRequestEvent(PlayFabRequestEvent<AddInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyAddInventoryItemsResultEvent(PlayFabResultEvent<AddInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyCreateDraftItemRequestEvent(PlayFabRequestEvent<CreateDraftItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyCreateDraftItemResultEvent(PlayFabResultEvent<CreateDraftItemResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyCreateUploadUrlsRequestEvent(PlayFabRequestEvent<CreateUploadUrlsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyCreateUploadUrlsResultEvent(PlayFabResultEvent<CreateUploadUrlsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyDeleteEntityItemReviewsRequestEvent(PlayFabRequestEvent<DeleteEntityItemReviewsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyDeleteEntityItemReviewsResultEvent(PlayFabResultEvent<DeleteEntityItemReviewsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyDeleteInventoryCollectionRequestEvent(PlayFabRequestEvent<DeleteInventoryCollectionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyDeleteInventoryCollectionResultEvent(PlayFabResultEvent<DeleteInventoryCollectionResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyDeleteInventoryItemsRequestEvent(PlayFabRequestEvent<DeleteInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyDeleteInventoryItemsResultEvent(PlayFabResultEvent<DeleteInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyDeleteItemRequestEvent(PlayFabRequestEvent<DeleteItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyDeleteItemResultEvent(PlayFabResultEvent<DeleteItemResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyExecuteInventoryOperationsRequestEvent(PlayFabRequestEvent<ExecuteInventoryOperationsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyExecuteInventoryOperationsResultEvent(PlayFabResultEvent<ExecuteInventoryOperationsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetCatalogConfigRequestEvent(PlayFabRequestEvent<GetCatalogConfigRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetCatalogConfigResultEvent(PlayFabResultEvent<GetCatalogConfigResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetDraftItemRequestEvent(PlayFabRequestEvent<GetDraftItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetDraftItemResultEvent(PlayFabResultEvent<GetDraftItemResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetDraftItemsRequestEvent(PlayFabRequestEvent<GetDraftItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetDraftItemsResultEvent(PlayFabResultEvent<GetDraftItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetEntityDraftItemsRequestEvent(PlayFabRequestEvent<GetEntityDraftItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetEntityDraftItemsResultEvent(PlayFabResultEvent<GetEntityDraftItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetEntityItemReviewRequestEvent(PlayFabRequestEvent<GetEntityItemReviewRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetEntityItemReviewResultEvent(PlayFabResultEvent<GetEntityItemReviewResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetInventoryCollectionIdsRequestEvent(PlayFabRequestEvent<GetInventoryCollectionIdsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetInventoryCollectionIdsResultEvent(PlayFabResultEvent<GetInventoryCollectionIdsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetInventoryItemsRequestEvent(PlayFabRequestEvent<GetInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetInventoryItemsResultEvent(PlayFabResultEvent<GetInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemContainersRequestEvent(PlayFabRequestEvent<GetItemContainersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemContainersResultEvent(PlayFabResultEvent<GetItemContainersResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemModerationStateRequestEvent(PlayFabRequestEvent<GetItemModerationStateRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemModerationStateResultEvent(PlayFabResultEvent<GetItemModerationStateResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemPublishStatusRequestEvent(PlayFabRequestEvent<GetItemPublishStatusRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemPublishStatusResultEvent(PlayFabResultEvent<GetItemPublishStatusResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemRequestEvent(PlayFabRequestEvent<GetItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemResultEvent(PlayFabResultEvent<GetItemResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemReviewsRequestEvent(PlayFabRequestEvent<GetItemReviewsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemReviewsResultEvent(PlayFabResultEvent<GetItemReviewsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemReviewSummaryRequestEvent(PlayFabRequestEvent<GetItemReviewSummaryRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemReviewSummaryResultEvent(PlayFabResultEvent<GetItemReviewSummaryResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemsRequestEvent(PlayFabRequestEvent<GetItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetItemsResultEvent(PlayFabResultEvent<GetItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetMicrosoftStoreAccessTokensRequestEvent(PlayFabRequestEvent<GetMicrosoftStoreAccessTokensRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyGetMicrosoftStoreAccessTokensResultEvent(PlayFabResultEvent<GetMicrosoftStoreAccessTokensResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyPublishDraftItemRequestEvent(PlayFabRequestEvent<PublishDraftItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyPublishDraftItemResultEvent(PlayFabResultEvent<PublishDraftItemResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyPurchaseInventoryItemsRequestEvent(PlayFabRequestEvent<PurchaseInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyPurchaseInventoryItemsResultEvent(PlayFabResultEvent<PurchaseInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemGooglePlayInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemGooglePlayInventoryItemsResultEvent(PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemNintendoEShopInventoryItemsResultEvent(PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemSteamInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyRedeemSteamInventoryItemsResultEvent(PlayFabResultEvent<RedeemSteamInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyReportItemRequestEvent(PlayFabRequestEvent<ReportItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyReportItemResultEvent(PlayFabResultEvent<ReportItemResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyReportItemReviewRequestEvent(PlayFabRequestEvent<ReportItemReviewRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyReportItemReviewResultEvent(PlayFabResultEvent<ReportItemReviewResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyReviewItemRequestEvent(PlayFabRequestEvent<ReviewItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyReviewItemResultEvent(PlayFabResultEvent<ReviewItemResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomySearchItemsRequestEvent(PlayFabRequestEvent<SearchItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomySearchItemsResultEvent(PlayFabResultEvent<SearchItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomySetItemModerationStateRequestEvent(PlayFabRequestEvent<SetItemModerationStateRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomySetItemModerationStateResultEvent(PlayFabResultEvent<SetItemModerationStateResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomySubmitItemReviewVoteRequestEvent(PlayFabRequestEvent<SubmitItemReviewVoteRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomySubmitItemReviewVoteResultEvent(PlayFabResultEvent<SubmitItemReviewVoteResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomySubtractInventoryItemsRequestEvent(PlayFabRequestEvent<SubtractInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomySubtractInventoryItemsResultEvent(PlayFabResultEvent<SubtractInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyTakedownItemReviewsRequestEvent(PlayFabRequestEvent<TakedownItemReviewsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyTakedownItemReviewsResultEvent(PlayFabResultEvent<TakedownItemReviewsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyTransferInventoryItemsRequestEvent(PlayFabRequestEvent<TransferInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyTransferInventoryItemsResultEvent(PlayFabResultEvent<TransferInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyUpdateCatalogConfigRequestEvent(PlayFabRequestEvent<UpdateCatalogConfigRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyUpdateCatalogConfigResultEvent(PlayFabResultEvent<UpdateCatalogConfigResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyUpdateDraftItemRequestEvent(PlayFabRequestEvent<UpdateDraftItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyUpdateDraftItemResultEvent(PlayFabResultEvent<UpdateDraftItemResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyUpdateInventoryItemsRequestEvent(PlayFabRequestEvent<UpdateInventoryItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEconomyUpdateInventoryItemsResultEvent(PlayFabResultEvent<UpdateInventoryItemsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEventsWriteEventsRequestEvent(PlayFabRequestEvent<WriteEventsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEventsWriteEventsResultEvent(PlayFabResultEvent<WriteEventsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnEventsWriteTelemetryEventsRequestEvent(PlayFabRequestEvent<WriteEventsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnEventsWriteTelemetryEventsResultEvent(PlayFabResultEvent<WriteEventsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnExecuteCloudScriptRequestEvent(PlayFabRequestEvent<ExecuteCloudScriptRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExecuteCloudScriptResultEvent(PlayFabResultEvent<ExecuteCloudScriptResult> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationCreateExclusionGroupRequestEvent(PlayFabRequestEvent<CreateExclusionGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationCreateExclusionGroupResultEvent(PlayFabResultEvent<CreateExclusionGroupResult> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationCreateExperimentRequestEvent(PlayFabRequestEvent<CreateExperimentRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationCreateExperimentResultEvent(PlayFabResultEvent<CreateExperimentResult> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationDeleteExclusionGroupRequestEvent(PlayFabRequestEvent<DeleteExclusionGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationDeleteExclusionGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationDeleteExperimentRequestEvent(PlayFabRequestEvent<DeleteExperimentRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationDeleteExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetExclusionGroupsRequestEvent(PlayFabRequestEvent<GetExclusionGroupsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetExclusionGroupsResultEvent(PlayFabResultEvent<GetExclusionGroupsResult> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetExclusionGroupTrafficRequestEvent(PlayFabRequestEvent<GetExclusionGroupTrafficRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetExclusionGroupTrafficResultEvent(PlayFabResultEvent<GetExclusionGroupTrafficResult> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetExperimentsRequestEvent(PlayFabRequestEvent<GetExperimentsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetExperimentsResultEvent(PlayFabResultEvent<GetExperimentsResult> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetLatestScorecardRequestEvent(PlayFabRequestEvent<GetLatestScorecardRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetLatestScorecardResultEvent(PlayFabResultEvent<GetLatestScorecardResult> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetTreatmentAssignmentRequestEvent(PlayFabRequestEvent<GetTreatmentAssignmentRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationGetTreatmentAssignmentResultEvent(PlayFabResultEvent<GetTreatmentAssignmentResult> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationStartExperimentRequestEvent(PlayFabRequestEvent<StartExperimentRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationStartExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationStopExperimentRequestEvent(PlayFabRequestEvent<StopExperimentRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationStopExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationUpdateExclusionGroupRequestEvent(PlayFabRequestEvent<UpdateExclusionGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationUpdateExclusionGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationUpdateExperimentRequestEvent(PlayFabRequestEvent<UpdateExperimentRequest> value) { }

	[CompilerGenerated]
	public void remove_OnExperimentationUpdateExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGetAccountInfoRequestEvent(PlayFabRequestEvent<GetAccountInfoRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetAccountInfoResultEvent(PlayFabResultEvent<GetAccountInfoResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetAdPlacementsRequestEvent(PlayFabRequestEvent<GetAdPlacementsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetAdPlacementsResultEvent(PlayFabResultEvent<GetAdPlacementsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetAllUsersCharactersRequestEvent(PlayFabRequestEvent<ListUsersCharactersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetAllUsersCharactersResultEvent(PlayFabResultEvent<ListUsersCharactersResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetCatalogItemsRequestEvent(PlayFabRequestEvent<GetCatalogItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetCatalogItemsResultEvent(PlayFabResultEvent<GetCatalogItemsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterDataRequestEvent(PlayFabRequestEvent<GetCharacterDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterDataResultEvent(PlayFabResultEvent<GetCharacterDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterInventoryRequestEvent(PlayFabRequestEvent<GetCharacterInventoryRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterInventoryResultEvent(PlayFabResultEvent<GetCharacterInventoryResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterLeaderboardRequestEvent(PlayFabRequestEvent<GetCharacterLeaderboardRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterLeaderboardResultEvent(PlayFabResultEvent<GetCharacterLeaderboardResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterReadOnlyDataRequestEvent(PlayFabRequestEvent<GetCharacterDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterReadOnlyDataResultEvent(PlayFabResultEvent<GetCharacterDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterStatisticsRequestEvent(PlayFabRequestEvent<GetCharacterStatisticsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetCharacterStatisticsResultEvent(PlayFabResultEvent<GetCharacterStatisticsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetContentDownloadUrlRequestEvent(PlayFabRequestEvent<GetContentDownloadUrlRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetContentDownloadUrlResultEvent(PlayFabResultEvent<GetContentDownloadUrlResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetCurrentGamesRequestEvent(PlayFabRequestEvent<CurrentGamesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetCurrentGamesResultEvent(PlayFabResultEvent<CurrentGamesResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetFriendLeaderboardAroundPlayerRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetFriendLeaderboardAroundPlayerResultEvent(PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetFriendLeaderboardRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetFriendLeaderboardResultEvent(PlayFabResultEvent<GetLeaderboardResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetFriendsListRequestEvent(PlayFabRequestEvent<GetFriendsListRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetFriendsListResultEvent(PlayFabResultEvent<GetFriendsListResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetGameServerRegionsRequestEvent(PlayFabRequestEvent<GameServerRegionsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetGameServerRegionsResultEvent(PlayFabResultEvent<GameServerRegionsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetLeaderboardAroundCharacterRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetLeaderboardAroundCharacterResultEvent(PlayFabResultEvent<GetLeaderboardAroundCharacterResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetLeaderboardAroundPlayerRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetLeaderboardAroundPlayerResultEvent(PlayFabResultEvent<GetLeaderboardAroundPlayerResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetLeaderboardForUserCharactersRequestEvent(PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetLeaderboardForUserCharactersResultEvent(PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetLeaderboardRequestEvent(PlayFabRequestEvent<GetLeaderboardRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetLeaderboardResultEvent(PlayFabResultEvent<GetLeaderboardResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPaymentTokenRequestEvent(PlayFabRequestEvent<GetPaymentTokenRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPaymentTokenResultEvent(PlayFabResultEvent<GetPaymentTokenResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPhotonAuthenticationTokenRequestEvent(PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPhotonAuthenticationTokenResultEvent(PlayFabResultEvent<GetPhotonAuthenticationTokenResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerCombinedInfoRequestEvent(PlayFabRequestEvent<GetPlayerCombinedInfoRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerCombinedInfoResultEvent(PlayFabResultEvent<GetPlayerCombinedInfoResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerProfileRequestEvent(PlayFabRequestEvent<GetPlayerProfileRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerProfileResultEvent(PlayFabResultEvent<GetPlayerProfileResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerSegmentsRequestEvent(PlayFabRequestEvent<GetPlayerSegmentsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerSegmentsResultEvent(PlayFabResultEvent<GetPlayerSegmentsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerStatisticsRequestEvent(PlayFabRequestEvent<GetPlayerStatisticsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerStatisticsResultEvent(PlayFabResultEvent<GetPlayerStatisticsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerStatisticVersionsRequestEvent(PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerStatisticVersionsResultEvent(PlayFabResultEvent<GetPlayerStatisticVersionsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerTagsRequestEvent(PlayFabRequestEvent<GetPlayerTagsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerTagsResultEvent(PlayFabResultEvent<GetPlayerTagsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerTradesRequestEvent(PlayFabRequestEvent<GetPlayerTradesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayerTradesResultEvent(PlayFabResultEvent<GetPlayerTradesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromFacebookIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromFacebookIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromGameCenterIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromGameCenterIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromGenericIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromGenericIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromGoogleIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromGoogleIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromKongregateIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromKongregateIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromPSNAccountIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromPSNAccountIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromSteamIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromSteamIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromTwitchIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromTwitchIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromXboxLiveIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPlayFabIDsFromXboxLiveIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPublisherDataRequestEvent(PlayFabRequestEvent<GetPublisherDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPublisherDataResultEvent(PlayFabResultEvent<GetPublisherDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetPurchaseRequestEvent(PlayFabRequestEvent<GetPurchaseRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetPurchaseResultEvent(PlayFabResultEvent<GetPurchaseResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetSharedGroupDataRequestEvent(PlayFabRequestEvent<GetSharedGroupDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetSharedGroupDataResultEvent(PlayFabResultEvent<GetSharedGroupDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetStoreItemsRequestEvent(PlayFabRequestEvent<GetStoreItemsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetStoreItemsResultEvent(PlayFabResultEvent<GetStoreItemsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetTimeRequestEvent(PlayFabRequestEvent<GetTimeRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetTimeResultEvent(PlayFabResultEvent<GetTimeResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetTitleDataRequestEvent(PlayFabRequestEvent<GetTitleDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetTitleDataResultEvent(PlayFabResultEvent<GetTitleDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetTitleNewsRequestEvent(PlayFabRequestEvent<GetTitleNewsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetTitleNewsResultEvent(PlayFabResultEvent<GetTitleNewsResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetTitlePublicKeyRequestEvent(PlayFabRequestEvent<GetTitlePublicKeyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetTitlePublicKeyResultEvent(PlayFabResultEvent<GetTitlePublicKeyResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetTradeStatusRequestEvent(PlayFabRequestEvent<GetTradeStatusRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetTradeStatusResultEvent(PlayFabResultEvent<GetTradeStatusResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserInventoryRequestEvent(PlayFabRequestEvent<GetUserInventoryRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserInventoryResultEvent(PlayFabResultEvent<GetUserInventoryResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserPublisherDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserPublisherDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserPublisherReadOnlyDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserPublisherReadOnlyDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserReadOnlyDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGetUserReadOnlyDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnGlobalErrorEvent(PlayFabErrorEvent value) { }

	[CompilerGenerated]
	public void remove_OnGrantCharacterToUserRequestEvent(PlayFabRequestEvent<GrantCharacterToUserRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGrantCharacterToUserResultEvent(PlayFabResultEvent<GrantCharacterToUserResult> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsAcceptGroupApplicationRequestEvent(PlayFabRequestEvent<AcceptGroupApplicationRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsAcceptGroupApplicationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsAcceptGroupInvitationRequestEvent(PlayFabRequestEvent<AcceptGroupInvitationRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsAcceptGroupInvitationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsAddMembersRequestEvent(PlayFabRequestEvent<AddMembersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsAddMembersResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsApplyToGroupRequestEvent(PlayFabRequestEvent<ApplyToGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsApplyToGroupResultEvent(PlayFabResultEvent<ApplyToGroupResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsBlockEntityRequestEvent(PlayFabRequestEvent<BlockEntityRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsBlockEntityResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsChangeMemberRoleRequestEvent(PlayFabRequestEvent<ChangeMemberRoleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsChangeMemberRoleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsCreateGroupRequestEvent(PlayFabRequestEvent<CreateGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsCreateGroupResultEvent(PlayFabResultEvent<CreateGroupResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsCreateRoleRequestEvent(PlayFabRequestEvent<CreateGroupRoleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsCreateRoleResultEvent(PlayFabResultEvent<CreateGroupRoleResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsDeleteGroupRequestEvent(PlayFabRequestEvent<DeleteGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsDeleteGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsDeleteRoleRequestEvent(PlayFabRequestEvent<DeleteRoleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsDeleteRoleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsGetGroupRequestEvent(PlayFabRequestEvent<GetGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsGetGroupResultEvent(PlayFabResultEvent<GetGroupResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsInviteToGroupRequestEvent(PlayFabRequestEvent<InviteToGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsInviteToGroupResultEvent(PlayFabResultEvent<InviteToGroupResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsIsMemberRequestEvent(PlayFabRequestEvent<IsMemberRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsIsMemberResultEvent(PlayFabResultEvent<IsMemberResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListGroupApplicationsRequestEvent(PlayFabRequestEvent<ListGroupApplicationsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListGroupApplicationsResultEvent(PlayFabResultEvent<ListGroupApplicationsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListGroupBlocksRequestEvent(PlayFabRequestEvent<ListGroupBlocksRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListGroupBlocksResultEvent(PlayFabResultEvent<ListGroupBlocksResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListGroupInvitationsRequestEvent(PlayFabRequestEvent<ListGroupInvitationsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListGroupInvitationsResultEvent(PlayFabResultEvent<ListGroupInvitationsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListGroupMembersRequestEvent(PlayFabRequestEvent<ListGroupMembersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListGroupMembersResultEvent(PlayFabResultEvent<ListGroupMembersResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListMembershipOpportunitiesRequestEvent(PlayFabRequestEvent<ListMembershipOpportunitiesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListMembershipOpportunitiesResultEvent(PlayFabResultEvent<ListMembershipOpportunitiesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListMembershipRequestEvent(PlayFabRequestEvent<ListMembershipRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsListMembershipResultEvent(PlayFabResultEvent<ListMembershipResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsRemoveGroupApplicationRequestEvent(PlayFabRequestEvent<RemoveGroupApplicationRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsRemoveGroupApplicationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsRemoveGroupInvitationRequestEvent(PlayFabRequestEvent<RemoveGroupInvitationRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsRemoveGroupInvitationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsRemoveMembersRequestEvent(PlayFabRequestEvent<RemoveMembersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsRemoveMembersResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsUnblockEntityRequestEvent(PlayFabRequestEvent<UnblockEntityRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsUnblockEntityResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsUpdateGroupRequestEvent(PlayFabRequestEvent<UpdateGroupRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsUpdateGroupResultEvent(PlayFabResultEvent<UpdateGroupResponse> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsUpdateRoleRequestEvent(PlayFabRequestEvent<UpdateGroupRoleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnGroupsUpdateRoleResultEvent(PlayFabResultEvent<UpdateGroupRoleResponse> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsGetDetailsRequestEvent(PlayFabRequestEvent<InsightsEmptyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsGetDetailsResultEvent(PlayFabResultEvent<InsightsGetDetailsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsGetLimitsRequestEvent(PlayFabRequestEvent<InsightsEmptyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsGetLimitsResultEvent(PlayFabResultEvent<InsightsGetLimitsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsGetOperationStatusRequestEvent(PlayFabRequestEvent<InsightsGetOperationStatusRequest> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsGetOperationStatusResultEvent(PlayFabResultEvent<InsightsGetOperationStatusResponse> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsGetPendingOperationsRequestEvent(PlayFabRequestEvent<InsightsGetPendingOperationsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsGetPendingOperationsResultEvent(PlayFabResultEvent<InsightsGetPendingOperationsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsSetPerformanceRequestEvent(PlayFabRequestEvent<InsightsSetPerformanceRequest> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsSetPerformanceResultEvent(PlayFabResultEvent<InsightsOperationResponse> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsSetStorageRetentionRequestEvent(PlayFabRequestEvent<InsightsSetStorageRetentionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnInsightsSetStorageRetentionResultEvent(PlayFabResultEvent<InsightsOperationResponse> value) { }

	[CompilerGenerated]
	public void remove_OnLinkAndroidDeviceIDRequestEvent(PlayFabRequestEvent<LinkAndroidDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkAndroidDeviceIDResultEvent(PlayFabResultEvent<LinkAndroidDeviceIDResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkAppleRequestEvent(PlayFabRequestEvent<LinkAppleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkAppleResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkCustomIDRequestEvent(PlayFabRequestEvent<LinkCustomIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkCustomIDResultEvent(PlayFabResultEvent<LinkCustomIDResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkFacebookAccountRequestEvent(PlayFabRequestEvent<LinkFacebookAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkFacebookAccountResultEvent(PlayFabResultEvent<LinkFacebookAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkFacebookInstantGamesIdResultEvent(PlayFabResultEvent<LinkFacebookInstantGamesIdResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkGameCenterAccountRequestEvent(PlayFabRequestEvent<LinkGameCenterAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkGameCenterAccountResultEvent(PlayFabResultEvent<LinkGameCenterAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkGoogleAccountRequestEvent(PlayFabRequestEvent<LinkGoogleAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkGoogleAccountResultEvent(PlayFabResultEvent<LinkGoogleAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkGooglePlayGamesServicesAccountRequestEvent(PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkGooglePlayGamesServicesAccountResultEvent(PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkIOSDeviceIDRequestEvent(PlayFabRequestEvent<LinkIOSDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkIOSDeviceIDResultEvent(PlayFabResultEvent<LinkIOSDeviceIDResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkKongregateRequestEvent(PlayFabRequestEvent<LinkKongregateAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkKongregateResultEvent(PlayFabResultEvent<LinkKongregateAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkNintendoServiceAccountRequestEvent(PlayFabRequestEvent<LinkNintendoServiceAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkNintendoServiceAccountResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkNintendoSwitchDeviceIdResultEvent(PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkOpenIdConnectRequestEvent(PlayFabRequestEvent<LinkOpenIdConnectRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkOpenIdConnectResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkPSNAccountRequestEvent(PlayFabRequestEvent<LinkPSNAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkPSNAccountResultEvent(PlayFabResultEvent<LinkPSNAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkSteamAccountRequestEvent(PlayFabRequestEvent<LinkSteamAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkSteamAccountResultEvent(PlayFabResultEvent<LinkSteamAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkTwitchRequestEvent(PlayFabRequestEvent<LinkTwitchAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkTwitchResultEvent(PlayFabResultEvent<LinkTwitchAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLinkXboxAccountRequestEvent(PlayFabRequestEvent<LinkXboxAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLinkXboxAccountResultEvent(PlayFabResultEvent<LinkXboxAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnLocalizationGetLanguageListRequestEvent(PlayFabRequestEvent<GetLanguageListRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLocalizationGetLanguageListResultEvent(PlayFabResultEvent<GetLanguageListResponse> value) { }

	[CompilerGenerated]
	public void remove_OnLoginResultEvent(PlayFabResultEvent<LoginResult> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithAndroidDeviceIDRequestEvent(PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithAppleRequestEvent(PlayFabRequestEvent<LoginWithAppleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithCustomIDRequestEvent(PlayFabRequestEvent<LoginWithCustomIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithEmailAddressRequestEvent(PlayFabRequestEvent<LoginWithEmailAddressRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithFacebookRequestEvent(PlayFabRequestEvent<LoginWithFacebookRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithGameCenterRequestEvent(PlayFabRequestEvent<LoginWithGameCenterRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithGoogleAccountRequestEvent(PlayFabRequestEvent<LoginWithGoogleAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithGooglePlayGamesServicesRequestEvent(PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithIOSDeviceIDRequestEvent(PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithKongregateRequestEvent(PlayFabRequestEvent<LoginWithKongregateRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithNintendoServiceAccountRequestEvent(PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithOpenIdConnectRequestEvent(PlayFabRequestEvent<LoginWithOpenIdConnectRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithPlayFabRequestEvent(PlayFabRequestEvent<LoginWithPlayFabRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithPSNRequestEvent(PlayFabRequestEvent<LoginWithPSNRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithSteamRequestEvent(PlayFabRequestEvent<LoginWithSteamRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithTwitchRequestEvent(PlayFabRequestEvent<LoginWithTwitchRequest> value) { }

	[CompilerGenerated]
	public void remove_OnLoginWithXboxRequestEvent(PlayFabRequestEvent<LoginWithXboxRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMatchmakeRequestEvent(PlayFabRequestEvent<MatchmakeRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMatchmakeResultEvent(PlayFabResultEvent<MatchmakeResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent(PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent(PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent(PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent(PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCancelMatchmakingTicketRequestEvent(PlayFabRequestEvent<CancelMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCancelMatchmakingTicketResultEvent(PlayFabResultEvent<CancelMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCancelServerBackfillTicketRequestEvent(PlayFabRequestEvent<CancelServerBackfillTicketRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCancelServerBackfillTicketResultEvent(PlayFabResultEvent<CancelServerBackfillTicketResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateBuildAliasRequestEvent(PlayFabRequestEvent<CreateBuildAliasRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateBuildWithCustomContainerRequestEvent(PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateBuildWithCustomContainerResultEvent(PlayFabResultEvent<CreateBuildWithCustomContainerResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateBuildWithManagedContainerRequestEvent(PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateBuildWithManagedContainerResultEvent(PlayFabResultEvent<CreateBuildWithManagedContainerResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent(PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateBuildWithProcessBasedServerResultEvent(PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateLobbyRequestEvent(PlayFabRequestEvent<CreateLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateLobbyResultEvent(PlayFabResultEvent<CreateLobbyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateMatchmakingTicketRequestEvent(PlayFabRequestEvent<CreateMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateMatchmakingTicketResultEvent(PlayFabResultEvent<CreateMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateRemoteUserRequestEvent(PlayFabRequestEvent<CreateRemoteUserRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateRemoteUserResultEvent(PlayFabResultEvent<CreateRemoteUserResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateServerBackfillTicketRequestEvent(PlayFabRequestEvent<CreateServerBackfillTicketRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateServerBackfillTicketResultEvent(PlayFabResultEvent<CreateServerBackfillTicketResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateServerMatchmakingTicketRequestEvent(PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateServerMatchmakingTicketResultEvent(PlayFabResultEvent<CreateMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent(PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent(PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteAssetRequestEvent(PlayFabRequestEvent<DeleteAssetRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteAssetResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteBuildAliasRequestEvent(PlayFabRequestEvent<DeleteBuildAliasRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteBuildAliasResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteBuildRegionRequestEvent(PlayFabRequestEvent<DeleteBuildRegionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteBuildRegionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteBuildRequestEvent(PlayFabRequestEvent<DeleteBuildRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteBuildResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteCertificateRequestEvent(PlayFabRequestEvent<DeleteCertificateRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteCertificateResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteContainerImageRepositoryRequestEvent(PlayFabRequestEvent<DeleteContainerImageRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteContainerImageRepositoryResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteLobbyRequestEvent(PlayFabRequestEvent<DeleteLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteRemoteUserRequestEvent(PlayFabRequestEvent<DeleteRemoteUserRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerDeleteRemoteUserResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerEnableMultiplayerServersForTitleRequestEvent(PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerEnableMultiplayerServersForTitleResultEvent(PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerFindFriendLobbiesRequestEvent(PlayFabRequestEvent<FindFriendLobbiesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerFindFriendLobbiesResultEvent(PlayFabResultEvent<FindFriendLobbiesResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerFindLobbiesRequestEvent(PlayFabRequestEvent<FindLobbiesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerFindLobbiesResultEvent(PlayFabResultEvent<FindLobbiesResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetAssetDownloadUrlRequestEvent(PlayFabRequestEvent<GetAssetDownloadUrlRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetAssetDownloadUrlResultEvent(PlayFabResultEvent<GetAssetDownloadUrlResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetAssetUploadUrlRequestEvent(PlayFabRequestEvent<GetAssetUploadUrlRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetAssetUploadUrlResultEvent(PlayFabResultEvent<GetAssetUploadUrlResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetBuildAliasRequestEvent(PlayFabRequestEvent<GetBuildAliasRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetBuildRequestEvent(PlayFabRequestEvent<GetBuildRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetBuildResultEvent(PlayFabResultEvent<GetBuildResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetContainerRegistryCredentialsRequestEvent(PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetContainerRegistryCredentialsResultEvent(PlayFabResultEvent<GetContainerRegistryCredentialsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetLobbyRequestEvent(PlayFabRequestEvent<GetLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetLobbyResultEvent(PlayFabResultEvent<GetLobbyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMatchmakingQueueRequestEvent(PlayFabRequestEvent<GetMatchmakingQueueRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMatchmakingQueueResultEvent(PlayFabResultEvent<GetMatchmakingQueueResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMatchmakingTicketRequestEvent(PlayFabRequestEvent<GetMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMatchmakingTicketResultEvent(PlayFabResultEvent<GetMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMatchRequestEvent(PlayFabRequestEvent<GetMatchRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMatchResultEvent(PlayFabResultEvent<GetMatchResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMultiplayerServerDetailsRequestEvent(PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMultiplayerServerDetailsResultEvent(PlayFabResultEvent<GetMultiplayerServerDetailsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMultiplayerServerLogsRequestEvent(PlayFabRequestEvent<GetMultiplayerServerLogsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMultiplayerServerLogsResultEvent(PlayFabResultEvent<GetMultiplayerServerLogsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent(PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent(PlayFabResultEvent<GetMultiplayerServerLogsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetQueueStatisticsRequestEvent(PlayFabRequestEvent<GetQueueStatisticsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetQueueStatisticsResultEvent(PlayFabResultEvent<GetQueueStatisticsResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetRemoteLoginEndpointRequestEvent(PlayFabRequestEvent<GetRemoteLoginEndpointRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetRemoteLoginEndpointResultEvent(PlayFabResultEvent<GetRemoteLoginEndpointResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetServerBackfillTicketRequestEvent(PlayFabRequestEvent<GetServerBackfillTicketRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetServerBackfillTicketResultEvent(PlayFabResultEvent<GetServerBackfillTicketResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent(PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent(PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent(PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent(PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent(PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent(PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerInviteToLobbyRequestEvent(PlayFabRequestEvent<InviteToLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerInviteToLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerJoinArrangedLobbyRequestEvent(PlayFabRequestEvent<JoinArrangedLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerJoinArrangedLobbyResultEvent(PlayFabResultEvent<JoinLobbyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerJoinLobbyRequestEvent(PlayFabRequestEvent<JoinLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerJoinLobbyResultEvent(PlayFabResultEvent<JoinLobbyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerJoinMatchmakingTicketRequestEvent(PlayFabRequestEvent<JoinMatchmakingTicketRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerJoinMatchmakingTicketResultEvent(PlayFabResultEvent<JoinMatchmakingTicketResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerLeaveLobbyRequestEvent(PlayFabRequestEvent<LeaveLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerLeaveLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListArchivedMultiplayerServersRequestEvent(PlayFabRequestEvent<ListMultiplayerServersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListArchivedMultiplayerServersResultEvent(PlayFabResultEvent<ListMultiplayerServersResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListAssetSummariesRequestEvent(PlayFabRequestEvent<ListAssetSummariesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListAssetSummariesResultEvent(PlayFabResultEvent<ListAssetSummariesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListBuildAliasesRequestEvent(PlayFabRequestEvent<ListBuildAliasesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListBuildAliasesResultEvent(PlayFabResultEvent<ListBuildAliasesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListBuildSummariesV2RequestEvent(PlayFabRequestEvent<ListBuildSummariesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListBuildSummariesV2ResultEvent(PlayFabResultEvent<ListBuildSummariesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListCertificateSummariesRequestEvent(PlayFabRequestEvent<ListCertificateSummariesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListCertificateSummariesResultEvent(PlayFabResultEvent<ListCertificateSummariesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListContainerImagesRequestEvent(PlayFabRequestEvent<ListContainerImagesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListContainerImagesResultEvent(PlayFabResultEvent<ListContainerImagesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListContainerImageTagsRequestEvent(PlayFabRequestEvent<ListContainerImageTagsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListContainerImageTagsResultEvent(PlayFabResultEvent<ListContainerImageTagsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListMatchmakingQueuesRequestEvent(PlayFabRequestEvent<ListMatchmakingQueuesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListMatchmakingQueuesResultEvent(PlayFabResultEvent<ListMatchmakingQueuesResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent(PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListMatchmakingTicketsForPlayerResultEvent(PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListMultiplayerServersRequestEvent(PlayFabRequestEvent<ListMultiplayerServersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListMultiplayerServersResultEvent(PlayFabResultEvent<ListMultiplayerServersResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListPartyQosServersRequestEvent(PlayFabRequestEvent<ListPartyQosServersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListPartyQosServersResultEvent(PlayFabResultEvent<ListPartyQosServersResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListQosServersForTitleRequestEvent(PlayFabRequestEvent<ListQosServersForTitleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListQosServersForTitleResultEvent(PlayFabResultEvent<ListQosServersForTitleResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent(PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListServerBackfillTicketsForPlayerResultEvent(PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent(PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent(PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListVirtualMachineSummariesRequestEvent(PlayFabRequestEvent<ListVirtualMachineSummariesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerListVirtualMachineSummariesResultEvent(PlayFabResultEvent<ListVirtualMachineSummariesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerRemoveMatchmakingQueueRequestEvent(PlayFabRequestEvent<RemoveMatchmakingQueueRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerRemoveMatchmakingQueueResultEvent(PlayFabResultEvent<RemoveMatchmakingQueueResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerRemoveMemberRequestEvent(PlayFabRequestEvent<RemoveMemberFromLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerRemoveMemberResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerRequestMultiplayerServerRequestEvent(PlayFabRequestEvent<RequestMultiplayerServerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerRequestMultiplayerServerResultEvent(PlayFabResultEvent<RequestMultiplayerServerResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent(PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerRolloverContainerRegistryCredentialsResultEvent(PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerSetMatchmakingQueueRequestEvent(PlayFabRequestEvent<SetMatchmakingQueueRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerSetMatchmakingQueueResultEvent(PlayFabResultEvent<SetMatchmakingQueueResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerShutdownMultiplayerServerRequestEvent(PlayFabRequestEvent<ShutdownMultiplayerServerRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerShutdownMultiplayerServerResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerSubscribeToLobbyResourceRequestEvent(PlayFabRequestEvent<SubscribeToLobbyResourceRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerSubscribeToLobbyResourceResultEvent(PlayFabResultEvent<SubscribeToLobbyResourceResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerSubscribeToMatchmakingResourceRequestEvent(PlayFabRequestEvent<SubscribeToMatchResourceRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerSubscribeToMatchmakingResourceResultEvent(PlayFabResultEvent<SubscribeToMatchResourceResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent(PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUnsubscribeFromLobbyResourceResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent(PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent(PlayFabResultEvent<UnsubscribeFromMatchResourceResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUntagContainerImageRequestEvent(PlayFabRequestEvent<UntagContainerImageRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUntagContainerImageResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateBuildAliasRequestEvent(PlayFabRequestEvent<UpdateBuildAliasRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateBuildNameRequestEvent(PlayFabRequestEvent<UpdateBuildNameRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateBuildNameResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateBuildRegionRequestEvent(PlayFabRequestEvent<UpdateBuildRegionRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateBuildRegionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateBuildRegionsRequestEvent(PlayFabRequestEvent<UpdateBuildRegionsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateBuildRegionsResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateLobbyRequestEvent(PlayFabRequestEvent<UpdateLobbyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUpdateLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUploadCertificateRequestEvent(PlayFabRequestEvent<UploadCertificateRequest> value) { }

	[CompilerGenerated]
	public void remove_OnMultiplayerUploadCertificateResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnOpenTradeRequestEvent(PlayFabRequestEvent<OpenTradeRequest> value) { }

	[CompilerGenerated]
	public void remove_OnOpenTradeResultEvent(PlayFabResultEvent<OpenTradeResponse> value) { }

	[CompilerGenerated]
	public void remove_OnPayForPurchaseRequestEvent(PlayFabRequestEvent<PayForPurchaseRequest> value) { }

	[CompilerGenerated]
	public void remove_OnPayForPurchaseResultEvent(PlayFabResultEvent<PayForPurchaseResult> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesGetGlobalPolicyRequestEvent(PlayFabRequestEvent<GetGlobalPolicyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesGetGlobalPolicyResultEvent(PlayFabResultEvent<GetGlobalPolicyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesGetProfileRequestEvent(PlayFabRequestEvent<GetEntityProfileRequest> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesGetProfileResultEvent(PlayFabResultEvent<GetEntityProfileResponse> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesGetProfilesRequestEvent(PlayFabRequestEvent<GetEntityProfilesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesGetProfilesResultEvent(PlayFabResultEvent<GetEntityProfilesResponse> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent(PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent(PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesSetGlobalPolicyRequestEvent(PlayFabRequestEvent<SetGlobalPolicyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesSetGlobalPolicyResultEvent(PlayFabResultEvent<SetGlobalPolicyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesSetProfileLanguageRequestEvent(PlayFabRequestEvent<SetProfileLanguageRequest> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesSetProfileLanguageResultEvent(PlayFabResultEvent<SetProfileLanguageResponse> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesSetProfilePolicyRequestEvent(PlayFabRequestEvent<SetEntityProfilePolicyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnProfilesSetProfilePolicyResultEvent(PlayFabResultEvent<SetEntityProfilePolicyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnPurchaseItemRequestEvent(PlayFabRequestEvent<PurchaseItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnPurchaseItemResultEvent(PlayFabResultEvent<PurchaseItemResult> value) { }

	[CompilerGenerated]
	public void remove_OnRedeemCouponRequestEvent(PlayFabRequestEvent<RedeemCouponRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRedeemCouponResultEvent(PlayFabResultEvent<RedeemCouponResult> value) { }

	[CompilerGenerated]
	public void remove_OnRefreshPSNAuthTokenRequestEvent(PlayFabRequestEvent<RefreshPSNAuthTokenRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRefreshPSNAuthTokenResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnRegisterForIOSPushNotificationRequestEvent(PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRegisterForIOSPushNotificationResultEvent(PlayFabResultEvent<RegisterForIOSPushNotificationResult> value) { }

	[CompilerGenerated]
	public void remove_OnRegisterPlayFabUserRequestEvent(PlayFabRequestEvent<RegisterPlayFabUserRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRegisterPlayFabUserResultEvent(PlayFabResultEvent<RegisterPlayFabUserResult> value) { }

	[CompilerGenerated]
	public void remove_OnRemoveContactEmailRequestEvent(PlayFabRequestEvent<RemoveContactEmailRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRemoveContactEmailResultEvent(PlayFabResultEvent<RemoveContactEmailResult> value) { }

	[CompilerGenerated]
	public void remove_OnRemoveFriendRequestEvent(PlayFabRequestEvent<RemoveFriendRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRemoveFriendResultEvent(PlayFabResultEvent<RemoveFriendResult> value) { }

	[CompilerGenerated]
	public void remove_OnRemoveGenericIDRequestEvent(PlayFabRequestEvent<RemoveGenericIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRemoveGenericIDResultEvent(PlayFabResultEvent<RemoveGenericIDResult> value) { }

	[CompilerGenerated]
	public void remove_OnRemoveSharedGroupMembersRequestEvent(PlayFabRequestEvent<RemoveSharedGroupMembersRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRemoveSharedGroupMembersResultEvent(PlayFabResultEvent<RemoveSharedGroupMembersResult> value) { }

	[CompilerGenerated]
	public void remove_OnReportAdActivityRequestEvent(PlayFabRequestEvent<ReportAdActivityRequest> value) { }

	[CompilerGenerated]
	public void remove_OnReportAdActivityResultEvent(PlayFabResultEvent<ReportAdActivityResult> value) { }

	[CompilerGenerated]
	public void remove_OnReportDeviceInfoRequestEvent(PlayFabRequestEvent<DeviceInfoRequest> value) { }

	[CompilerGenerated]
	public void remove_OnReportDeviceInfoResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnReportPlayerRequestEvent(PlayFabRequestEvent<ReportPlayerClientRequest> value) { }

	[CompilerGenerated]
	public void remove_OnReportPlayerResultEvent(PlayFabResultEvent<ReportPlayerClientResult> value) { }

	[CompilerGenerated]
	public void remove_OnRestoreIOSPurchasesRequestEvent(PlayFabRequestEvent<RestoreIOSPurchasesRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRestoreIOSPurchasesResultEvent(PlayFabResultEvent<RestoreIOSPurchasesResult> value) { }

	[CompilerGenerated]
	public void remove_OnRewardAdActivityRequestEvent(PlayFabRequestEvent<RewardAdActivityRequest> value) { }

	[CompilerGenerated]
	public void remove_OnRewardAdActivityResultEvent(PlayFabResultEvent<RewardAdActivityResult> value) { }

	[CompilerGenerated]
	public void remove_OnSendAccountRecoveryEmailRequestEvent(PlayFabRequestEvent<SendAccountRecoveryEmailRequest> value) { }

	[CompilerGenerated]
	public void remove_OnSendAccountRecoveryEmailResultEvent(PlayFabResultEvent<SendAccountRecoveryEmailResult> value) { }

	[CompilerGenerated]
	public void remove_OnSetFriendTagsRequestEvent(PlayFabRequestEvent<SetFriendTagsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnSetFriendTagsResultEvent(PlayFabResultEvent<SetFriendTagsResult> value) { }

	[CompilerGenerated]
	public void remove_OnSetPlayerSecretRequestEvent(PlayFabRequestEvent<SetPlayerSecretRequest> value) { }

	[CompilerGenerated]
	public void remove_OnSetPlayerSecretResultEvent(PlayFabResultEvent<SetPlayerSecretResult> value) { }

	[CompilerGenerated]
	public void remove_OnStartPurchaseRequestEvent(PlayFabRequestEvent<StartPurchaseRequest> value) { }

	[CompilerGenerated]
	public void remove_OnStartPurchaseResultEvent(PlayFabResultEvent<StartPurchaseResult> value) { }

	[CompilerGenerated]
	public void remove_OnSubtractUserVirtualCurrencyRequestEvent(PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> value) { }

	[CompilerGenerated]
	public void remove_OnSubtractUserVirtualCurrencyResultEvent(PlayFabResultEvent<ModifyUserVirtualCurrencyResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkAndroidDeviceIDRequestEvent(PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkAndroidDeviceIDResultEvent(PlayFabResultEvent<UnlinkAndroidDeviceIDResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkAppleRequestEvent(PlayFabRequestEvent<UnlinkAppleRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkAppleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkCustomIDRequestEvent(PlayFabRequestEvent<UnlinkCustomIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkCustomIDResultEvent(PlayFabResultEvent<UnlinkCustomIDResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkFacebookAccountRequestEvent(PlayFabRequestEvent<UnlinkFacebookAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkFacebookAccountResultEvent(PlayFabResultEvent<UnlinkFacebookAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkFacebookInstantGamesIdResultEvent(PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkGameCenterAccountRequestEvent(PlayFabRequestEvent<UnlinkGameCenterAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkGameCenterAccountResultEvent(PlayFabResultEvent<UnlinkGameCenterAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkGoogleAccountRequestEvent(PlayFabRequestEvent<UnlinkGoogleAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkGoogleAccountResultEvent(PlayFabResultEvent<UnlinkGoogleAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkGooglePlayGamesServicesAccountRequestEvent(PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkGooglePlayGamesServicesAccountResultEvent(PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkIOSDeviceIDRequestEvent(PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkIOSDeviceIDResultEvent(PlayFabResultEvent<UnlinkIOSDeviceIDResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkKongregateRequestEvent(PlayFabRequestEvent<UnlinkKongregateAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkKongregateResultEvent(PlayFabResultEvent<UnlinkKongregateAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkNintendoServiceAccountRequestEvent(PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkNintendoServiceAccountResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkNintendoSwitchDeviceIdResultEvent(PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkOpenIdConnectRequestEvent(PlayFabRequestEvent<UnlinkOpenIdConnectRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkOpenIdConnectResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkPSNAccountRequestEvent(PlayFabRequestEvent<UnlinkPSNAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkPSNAccountResultEvent(PlayFabResultEvent<UnlinkPSNAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkSteamAccountRequestEvent(PlayFabRequestEvent<UnlinkSteamAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkSteamAccountResultEvent(PlayFabResultEvent<UnlinkSteamAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkTwitchRequestEvent(PlayFabRequestEvent<UnlinkTwitchAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkTwitchResultEvent(PlayFabResultEvent<UnlinkTwitchAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkXboxAccountRequestEvent(PlayFabRequestEvent<UnlinkXboxAccountRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlinkXboxAccountResultEvent(PlayFabResultEvent<UnlinkXboxAccountResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlockContainerInstanceRequestEvent(PlayFabRequestEvent<UnlockContainerInstanceRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlockContainerInstanceResultEvent(PlayFabResultEvent<UnlockContainerItemResult> value) { }

	[CompilerGenerated]
	public void remove_OnUnlockContainerItemRequestEvent(PlayFabRequestEvent<UnlockContainerItemRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUnlockContainerItemResultEvent(PlayFabResultEvent<UnlockContainerItemResult> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateAvatarUrlRequestEvent(PlayFabRequestEvent<UpdateAvatarUrlRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateAvatarUrlResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateCharacterDataRequestEvent(PlayFabRequestEvent<UpdateCharacterDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateCharacterDataResultEvent(PlayFabResultEvent<UpdateCharacterDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateCharacterStatisticsRequestEvent(PlayFabRequestEvent<UpdateCharacterStatisticsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateCharacterStatisticsResultEvent(PlayFabResultEvent<UpdateCharacterStatisticsResult> value) { }

	[CompilerGenerated]
	public void remove_OnUpdatePlayerStatisticsRequestEvent(PlayFabRequestEvent<UpdatePlayerStatisticsRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUpdatePlayerStatisticsResultEvent(PlayFabResultEvent<UpdatePlayerStatisticsResult> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateSharedGroupDataRequestEvent(PlayFabRequestEvent<UpdateSharedGroupDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateSharedGroupDataResultEvent(PlayFabResultEvent<UpdateSharedGroupDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateUserDataRequestEvent(PlayFabRequestEvent<UpdateUserDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateUserDataResultEvent(PlayFabResultEvent<UpdateUserDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateUserPublisherDataRequestEvent(PlayFabRequestEvent<UpdateUserDataRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateUserPublisherDataResultEvent(PlayFabResultEvent<UpdateUserDataResult> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateUserTitleDisplayNameRequestEvent(PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> value) { }

	[CompilerGenerated]
	public void remove_OnUpdateUserTitleDisplayNameResultEvent(PlayFabResultEvent<UpdateUserTitleDisplayNameResult> value) { }

	[CompilerGenerated]
	public void remove_OnValidateAmazonIAPReceiptRequestEvent(PlayFabRequestEvent<ValidateAmazonReceiptRequest> value) { }

	[CompilerGenerated]
	public void remove_OnValidateAmazonIAPReceiptResultEvent(PlayFabResultEvent<ValidateAmazonReceiptResult> value) { }

	[CompilerGenerated]
	public void remove_OnValidateGooglePlayPurchaseRequestEvent(PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> value) { }

	[CompilerGenerated]
	public void remove_OnValidateGooglePlayPurchaseResultEvent(PlayFabResultEvent<ValidateGooglePlayPurchaseResult> value) { }

	[CompilerGenerated]
	public void remove_OnValidateIOSReceiptRequestEvent(PlayFabRequestEvent<ValidateIOSReceiptRequest> value) { }

	[CompilerGenerated]
	public void remove_OnValidateIOSReceiptResultEvent(PlayFabResultEvent<ValidateIOSReceiptResult> value) { }

	[CompilerGenerated]
	public void remove_OnValidateWindowsStoreReceiptRequestEvent(PlayFabRequestEvent<ValidateWindowsReceiptRequest> value) { }

	[CompilerGenerated]
	public void remove_OnValidateWindowsStoreReceiptResultEvent(PlayFabResultEvent<ValidateWindowsReceiptResult> value) { }

	[CompilerGenerated]
	public void remove_OnWriteCharacterEventRequestEvent(PlayFabRequestEvent<WriteClientCharacterEventRequest> value) { }

	[CompilerGenerated]
	public void remove_OnWriteCharacterEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	[CompilerGenerated]
	public void remove_OnWritePlayerEventRequestEvent(PlayFabRequestEvent<WriteClientPlayerEventRequest> value) { }

	[CompilerGenerated]
	public void remove_OnWritePlayerEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	[CompilerGenerated]
	public void remove_OnWriteTitleEventRequestEvent(PlayFabRequestEvent<WriteTitleEventRequest> value) { }

	[CompilerGenerated]
	public void remove_OnWriteTitleEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	public void UnregisterInstance(object instance) { }

}

