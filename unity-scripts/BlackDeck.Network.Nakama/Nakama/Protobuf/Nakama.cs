using System;
using System.CodeDom.Compiler;
using System.Threading;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace Nakama.Protobuf;

public static class Nakama
{
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static class __Helper_MessageCache<T>
	{
		public static readonly bool IsBufferMessage;
	}

	public class NakamaClient : ClientBase<NakamaClient>
	{
		[GeneratedCode("grpc_csharp_plugin", null)]
		public NakamaClient(ChannelBase channel)
		{
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public NakamaClient(CallInvoker callInvoker)
		{
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected NakamaClient()
		{
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected NakamaClient(ClientBaseConfiguration configuration)
		{
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty AddFriends(AddFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty AddFriends(AddFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> AddFriendsAsync(AddFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> AddFriendsAsync(AddFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty AddGroupUsers(AddGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty AddGroupUsers(AddGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> AddGroupUsersAsync(AddGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> AddGroupUsersAsync(AddGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session SessionRefresh(SessionRefreshRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session SessionRefresh(SessionRefreshRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> SessionRefreshAsync(SessionRefreshRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> SessionRefreshAsync(SessionRefreshRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty SessionLogout(SessionLogoutRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty SessionLogout(SessionLogoutRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> SessionLogoutAsync(SessionLogoutRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> SessionLogoutAsync(SessionLogoutRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateApple(AuthenticateAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateApple(AuthenticateAppleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateAppleAsync(AuthenticateAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateAppleAsync(AuthenticateAppleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateCustom(AuthenticateCustomRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateCustom(AuthenticateCustomRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateCustomAsync(AuthenticateCustomRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateCustomAsync(AuthenticateCustomRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateDevice(AuthenticateDeviceRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateDevice(AuthenticateDeviceRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateDeviceAsync(AuthenticateDeviceRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateDeviceAsync(AuthenticateDeviceRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateEmail(AuthenticateEmailRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateEmail(AuthenticateEmailRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateEmailAsync(AuthenticateEmailRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateEmailAsync(AuthenticateEmailRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateFacebook(AuthenticateFacebookRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateFacebook(AuthenticateFacebookRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateFacebookAsync(AuthenticateFacebookRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateFacebookAsync(AuthenticateFacebookRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateFacebookInstantGame(AuthenticateFacebookInstantGameRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateFacebookInstantGame(AuthenticateFacebookInstantGameRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateFacebookInstantGameAsync(AuthenticateFacebookInstantGameRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateFacebookInstantGameAsync(AuthenticateFacebookInstantGameRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateGameCenter(AuthenticateGameCenterRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateGameCenter(AuthenticateGameCenterRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateGameCenterAsync(AuthenticateGameCenterRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateGameCenterAsync(AuthenticateGameCenterRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateGoogle(AuthenticateGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateGoogle(AuthenticateGoogleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateGoogleAsync(AuthenticateGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateGoogleAsync(AuthenticateGoogleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateSteam(AuthenticateSteamRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Session AuthenticateSteam(AuthenticateSteamRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateSteamAsync(AuthenticateSteamRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Session> AuthenticateSteamAsync(AuthenticateSteamRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty BanGroupUsers(BanGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty BanGroupUsers(BanGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> BanGroupUsersAsync(BanGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> BanGroupUsersAsync(BanGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty BlockFriends(BlockFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty BlockFriends(BlockFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> BlockFriendsAsync(BlockFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> BlockFriendsAsync(BlockFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Group CreateGroup(CreateGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Group CreateGroup(CreateGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Group> CreateGroupAsync(CreateGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Group> CreateGroupAsync(CreateGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteAccount(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteAccount(Empty request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteAccountAsync(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteAccountAsync(Empty request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteFriends(DeleteFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteFriends(DeleteFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteFriendsAsync(DeleteFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteFriendsAsync(DeleteFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteGroup(DeleteGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteGroup(DeleteGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteGroupAsync(DeleteGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteGroupAsync(DeleteGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteLeaderboardRecord(DeleteLeaderboardRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteLeaderboardRecord(DeleteLeaderboardRecordRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteLeaderboardRecordAsync(DeleteLeaderboardRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteLeaderboardRecordAsync(DeleteLeaderboardRecordRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteNotifications(DeleteNotificationsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteNotifications(DeleteNotificationsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteNotificationsAsync(DeleteNotificationsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteNotificationsAsync(DeleteNotificationsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteTournamentRecord(DeleteTournamentRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteTournamentRecord(DeleteTournamentRecordRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteTournamentRecordAsync(DeleteTournamentRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteTournamentRecordAsync(DeleteTournamentRecordRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteStorageObjects(DeleteStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DeleteStorageObjects(DeleteStorageObjectsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteStorageObjectsAsync(DeleteStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DeleteStorageObjectsAsync(DeleteStorageObjectsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty Event(Event request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty Event(Event request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> EventAsync(Event request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> EventAsync(Event request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Account GetAccount(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Account GetAccount(Empty request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Account> GetAccountAsync(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Account> GetAccountAsync(Empty request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Users GetUsers(GetUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Users GetUsers(GetUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Users> GetUsersAsync(GetUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Users> GetUsersAsync(GetUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatedSubscription GetSubscription(GetSubscriptionRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatedSubscription GetSubscription(GetSubscriptionRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatedSubscription> GetSubscriptionAsync(GetSubscriptionRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatedSubscription> GetSubscriptionAsync(GetSubscriptionRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual MatchmakerStats GetMatchmakerStats(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual MatchmakerStats GetMatchmakerStats(Empty request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<MatchmakerStats> GetMatchmakerStatsAsync(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<MatchmakerStats> GetMatchmakerStatsAsync(Empty request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty Healthcheck(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty Healthcheck(Empty request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> HealthcheckAsync(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> HealthcheckAsync(Empty request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty ImportFacebookFriends(ImportFacebookFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty ImportFacebookFriends(ImportFacebookFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> ImportFacebookFriendsAsync(ImportFacebookFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> ImportFacebookFriendsAsync(ImportFacebookFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty ImportSteamFriends(ImportSteamFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty ImportSteamFriends(ImportSteamFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> ImportSteamFriendsAsync(ImportSteamFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> ImportSteamFriendsAsync(ImportSteamFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty JoinGroup(JoinGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty JoinGroup(JoinGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> JoinGroupAsync(JoinGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> JoinGroupAsync(JoinGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty JoinTournament(JoinTournamentRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty JoinTournament(JoinTournamentRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> JoinTournamentAsync(JoinTournamentRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> JoinTournamentAsync(JoinTournamentRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty KickGroupUsers(KickGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty KickGroupUsers(KickGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> KickGroupUsersAsync(KickGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> KickGroupUsersAsync(KickGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LeaveGroup(LeaveGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LeaveGroup(LeaveGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LeaveGroupAsync(LeaveGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LeaveGroupAsync(LeaveGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkApple(AccountApple request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkApple(AccountApple request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkAppleAsync(AccountApple request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkAppleAsync(AccountApple request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkCustom(AccountCustom request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkCustom(AccountCustom request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkCustomAsync(AccountCustom request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkCustomAsync(AccountCustom request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkDevice(AccountDevice request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkDevice(AccountDevice request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkDeviceAsync(AccountDevice request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkDeviceAsync(AccountDevice request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkEmail(AccountEmail request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkEmail(AccountEmail request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkEmailAsync(AccountEmail request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkEmailAsync(AccountEmail request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkFacebook(LinkFacebookRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkFacebook(LinkFacebookRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkFacebookAsync(LinkFacebookRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkFacebookAsync(LinkFacebookRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkFacebookInstantGame(AccountFacebookInstantGame request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkFacebookInstantGame(AccountFacebookInstantGame request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkFacebookInstantGameAsync(AccountFacebookInstantGame request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkFacebookInstantGameAsync(AccountFacebookInstantGame request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkGameCenter(AccountGameCenter request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkGameCenter(AccountGameCenter request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkGameCenterAsync(AccountGameCenter request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkGameCenterAsync(AccountGameCenter request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkGoogle(AccountGoogle request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkGoogle(AccountGoogle request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkGoogleAsync(AccountGoogle request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkGoogleAsync(AccountGoogle request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkSteam(LinkSteamRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty LinkSteam(LinkSteamRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkSteamAsync(LinkSteamRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> LinkSteamAsync(LinkSteamRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ChannelMessageList ListChannelMessages(ListChannelMessagesRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ChannelMessageList ListChannelMessages(ListChannelMessagesRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ChannelMessageList> ListChannelMessagesAsync(ListChannelMessagesRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ChannelMessageList> ListChannelMessagesAsync(ListChannelMessagesRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual FriendList ListFriends(ListFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual FriendList ListFriends(ListFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<FriendList> ListFriendsAsync(ListFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<FriendList> ListFriendsAsync(ListFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual FriendsOfFriendsList ListFriendsOfFriends(ListFriendsOfFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual FriendsOfFriendsList ListFriendsOfFriends(ListFriendsOfFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<FriendsOfFriendsList> ListFriendsOfFriendsAsync(ListFriendsOfFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<FriendsOfFriendsList> ListFriendsOfFriendsAsync(ListFriendsOfFriendsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual GroupList ListGroups(ListGroupsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual GroupList ListGroups(ListGroupsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<GroupList> ListGroupsAsync(ListGroupsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<GroupList> ListGroupsAsync(ListGroupsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual GroupUserList ListGroupUsers(ListGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual GroupUserList ListGroupUsers(ListGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<GroupUserList> ListGroupUsersAsync(ListGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<GroupUserList> ListGroupUsersAsync(ListGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual LeaderboardRecordList ListLeaderboardRecords(ListLeaderboardRecordsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual LeaderboardRecordList ListLeaderboardRecords(ListLeaderboardRecordsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<LeaderboardRecordList> ListLeaderboardRecordsAsync(ListLeaderboardRecordsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<LeaderboardRecordList> ListLeaderboardRecordsAsync(ListLeaderboardRecordsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual LeaderboardRecordList ListLeaderboardRecordsAroundOwner(ListLeaderboardRecordsAroundOwnerRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual LeaderboardRecordList ListLeaderboardRecordsAroundOwner(ListLeaderboardRecordsAroundOwnerRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<LeaderboardRecordList> ListLeaderboardRecordsAroundOwnerAsync(ListLeaderboardRecordsAroundOwnerRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<LeaderboardRecordList> ListLeaderboardRecordsAroundOwnerAsync(ListLeaderboardRecordsAroundOwnerRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual MatchList ListMatches(ListMatchesRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual MatchList ListMatches(ListMatchesRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<MatchList> ListMatchesAsync(ListMatchesRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<MatchList> ListMatchesAsync(ListMatchesRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual NotificationList ListNotifications(ListNotificationsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual NotificationList ListNotifications(ListNotificationsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<NotificationList> ListNotificationsAsync(ListNotificationsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<NotificationList> ListNotificationsAsync(ListNotificationsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual StorageObjectList ListStorageObjects(ListStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual StorageObjectList ListStorageObjects(ListStorageObjectsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<StorageObjectList> ListStorageObjectsAsync(ListStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<StorageObjectList> ListStorageObjectsAsync(ListStorageObjectsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual SubscriptionList ListSubscriptions(ListSubscriptionsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual SubscriptionList ListSubscriptions(ListSubscriptionsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<SubscriptionList> ListSubscriptionsAsync(ListSubscriptionsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<SubscriptionList> ListSubscriptionsAsync(ListSubscriptionsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual TournamentList ListTournaments(ListTournamentsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual TournamentList ListTournaments(ListTournamentsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<TournamentList> ListTournamentsAsync(ListTournamentsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<TournamentList> ListTournamentsAsync(ListTournamentsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual TournamentRecordList ListTournamentRecords(ListTournamentRecordsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual TournamentRecordList ListTournamentRecords(ListTournamentRecordsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<TournamentRecordList> ListTournamentRecordsAsync(ListTournamentRecordsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<TournamentRecordList> ListTournamentRecordsAsync(ListTournamentRecordsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual TournamentRecordList ListTournamentRecordsAroundOwner(ListTournamentRecordsAroundOwnerRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual TournamentRecordList ListTournamentRecordsAroundOwner(ListTournamentRecordsAroundOwnerRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<TournamentRecordList> ListTournamentRecordsAroundOwnerAsync(ListTournamentRecordsAroundOwnerRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<TournamentRecordList> ListTournamentRecordsAroundOwnerAsync(ListTournamentRecordsAroundOwnerRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual UserGroupList ListUserGroups(ListUserGroupsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual UserGroupList ListUserGroups(ListUserGroupsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<UserGroupList> ListUserGroupsAsync(ListUserGroupsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<UserGroupList> ListUserGroupsAsync(ListUserGroupsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty PromoteGroupUsers(PromoteGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty PromoteGroupUsers(PromoteGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> PromoteGroupUsersAsync(PromoteGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> PromoteGroupUsersAsync(PromoteGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DemoteGroupUsers(DemoteGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty DemoteGroupUsers(DemoteGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DemoteGroupUsersAsync(DemoteGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> DemoteGroupUsersAsync(DemoteGroupUsersRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual StorageObjects ReadStorageObjects(ReadStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual StorageObjects ReadStorageObjects(ReadStorageObjectsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<StorageObjects> ReadStorageObjectsAsync(ReadStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<StorageObjects> ReadStorageObjectsAsync(ReadStorageObjectsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Rpc RpcFunc(Rpc request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Rpc RpcFunc(Rpc request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Rpc> RpcFuncAsync(Rpc request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Rpc> RpcFuncAsync(Rpc request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkApple(AccountApple request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkApple(AccountApple request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkAppleAsync(AccountApple request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkAppleAsync(AccountApple request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkCustom(AccountCustom request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkCustom(AccountCustom request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkCustomAsync(AccountCustom request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkCustomAsync(AccountCustom request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkDevice(AccountDevice request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkDevice(AccountDevice request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkDeviceAsync(AccountDevice request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkDeviceAsync(AccountDevice request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkEmail(AccountEmail request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkEmail(AccountEmail request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkEmailAsync(AccountEmail request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkEmailAsync(AccountEmail request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkFacebook(AccountFacebook request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkFacebook(AccountFacebook request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkFacebookAsync(AccountFacebook request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkFacebookAsync(AccountFacebook request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkFacebookInstantGame(AccountFacebookInstantGame request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkFacebookInstantGame(AccountFacebookInstantGame request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkFacebookInstantGameAsync(AccountFacebookInstantGame request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkFacebookInstantGameAsync(AccountFacebookInstantGame request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkGameCenter(AccountGameCenter request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkGameCenter(AccountGameCenter request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkGameCenterAsync(AccountGameCenter request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkGameCenterAsync(AccountGameCenter request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkGoogle(AccountGoogle request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkGoogle(AccountGoogle request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkGoogleAsync(AccountGoogle request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkGoogleAsync(AccountGoogle request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkSteam(AccountSteam request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UnlinkSteam(AccountSteam request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkSteamAsync(AccountSteam request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UnlinkSteamAsync(AccountSteam request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UpdateAccount(UpdateAccountRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UpdateAccount(UpdateAccountRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UpdateAccountAsync(UpdateAccountRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UpdateAccountAsync(UpdateAccountRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UpdateGroup(UpdateGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual Empty UpdateGroup(UpdateGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UpdateGroupAsync(UpdateGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<Empty> UpdateGroupAsync(UpdateGroupRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatePurchaseResponse ValidatePurchaseApple(ValidatePurchaseAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatePurchaseResponse ValidatePurchaseApple(ValidatePurchaseAppleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseAppleAsync(ValidatePurchaseAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseAppleAsync(ValidatePurchaseAppleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidateSubscriptionResponse ValidateSubscriptionApple(ValidateSubscriptionAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidateSubscriptionResponse ValidateSubscriptionApple(ValidateSubscriptionAppleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidateSubscriptionResponse> ValidateSubscriptionAppleAsync(ValidateSubscriptionAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidateSubscriptionResponse> ValidateSubscriptionAppleAsync(ValidateSubscriptionAppleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatePurchaseResponse ValidatePurchaseGoogle(ValidatePurchaseGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatePurchaseResponse ValidatePurchaseGoogle(ValidatePurchaseGoogleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseGoogleAsync(ValidatePurchaseGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseGoogleAsync(ValidatePurchaseGoogleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidateSubscriptionResponse ValidateSubscriptionGoogle(ValidateSubscriptionGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidateSubscriptionResponse ValidateSubscriptionGoogle(ValidateSubscriptionGoogleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidateSubscriptionResponse> ValidateSubscriptionGoogleAsync(ValidateSubscriptionGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidateSubscriptionResponse> ValidateSubscriptionGoogleAsync(ValidateSubscriptionGoogleRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatePurchaseResponse ValidatePurchaseHuawei(ValidatePurchaseHuaweiRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatePurchaseResponse ValidatePurchaseHuawei(ValidatePurchaseHuaweiRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseHuaweiAsync(ValidatePurchaseHuaweiRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseHuaweiAsync(ValidatePurchaseHuaweiRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatePurchaseResponse ValidatePurchaseFacebookInstant(ValidatePurchaseFacebookInstantRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual ValidatePurchaseResponse ValidatePurchaseFacebookInstant(ValidatePurchaseFacebookInstantRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseFacebookInstantAsync(ValidatePurchaseFacebookInstantRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseFacebookInstantAsync(ValidatePurchaseFacebookInstantRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual LeaderboardRecord WriteLeaderboardRecord(WriteLeaderboardRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual LeaderboardRecord WriteLeaderboardRecord(WriteLeaderboardRecordRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<LeaderboardRecord> WriteLeaderboardRecordAsync(WriteLeaderboardRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<LeaderboardRecord> WriteLeaderboardRecordAsync(WriteLeaderboardRecordRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual StorageObjectAcks WriteStorageObjects(WriteStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual StorageObjectAcks WriteStorageObjects(WriteStorageObjectsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<StorageObjectAcks> WriteStorageObjectsAsync(WriteStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<StorageObjectAcks> WriteStorageObjectsAsync(WriteStorageObjectsRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual LeaderboardRecord WriteTournamentRecord(WriteTournamentRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual LeaderboardRecord WriteTournamentRecord(WriteTournamentRecordRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<LeaderboardRecord> WriteTournamentRecordAsync(WriteTournamentRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		public virtual AsyncUnaryCall<LeaderboardRecord> WriteTournamentRecordAsync(WriteTournamentRecordRequest request, CallOptions options)
		{
			return null;
		}

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected override NakamaClient NewInstance(ClientBaseConfiguration configuration)
		{
			return null;
		}
	}

	public interface ILogger
	{
	}

	private static readonly string __ServiceName;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AddFriendsRequest> __Marshaller_nakama_api_AddFriendsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<Empty> __Marshaller_google_protobuf_Empty;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AddGroupUsersRequest> __Marshaller_nakama_api_AddGroupUsersRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SessionRefreshRequest> __Marshaller_nakama_api_SessionRefreshRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<Session> __Marshaller_nakama_api_Session;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SessionLogoutRequest> __Marshaller_nakama_api_SessionLogoutRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateAppleRequest> __Marshaller_nakama_api_AuthenticateAppleRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateCustomRequest> __Marshaller_nakama_api_AuthenticateCustomRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateDeviceRequest> __Marshaller_nakama_api_AuthenticateDeviceRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateEmailRequest> __Marshaller_nakama_api_AuthenticateEmailRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateFacebookRequest> __Marshaller_nakama_api_AuthenticateFacebookRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateFacebookInstantGameRequest> __Marshaller_nakama_api_AuthenticateFacebookInstantGameRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateGameCenterRequest> __Marshaller_nakama_api_AuthenticateGameCenterRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateGoogleRequest> __Marshaller_nakama_api_AuthenticateGoogleRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AuthenticateSteamRequest> __Marshaller_nakama_api_AuthenticateSteamRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<BanGroupUsersRequest> __Marshaller_nakama_api_BanGroupUsersRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<BlockFriendsRequest> __Marshaller_nakama_api_BlockFriendsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<CreateGroupRequest> __Marshaller_nakama_api_CreateGroupRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<Group> __Marshaller_nakama_api_Group;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DeleteFriendsRequest> __Marshaller_nakama_api_DeleteFriendsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DeleteGroupRequest> __Marshaller_nakama_api_DeleteGroupRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DeleteLeaderboardRecordRequest> __Marshaller_nakama_api_DeleteLeaderboardRecordRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DeleteNotificationsRequest> __Marshaller_nakama_api_DeleteNotificationsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DeleteTournamentRecordRequest> __Marshaller_nakama_api_DeleteTournamentRecordRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DeleteStorageObjectsRequest> __Marshaller_nakama_api_DeleteStorageObjectsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<Event> __Marshaller_nakama_api_Event;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<Account> __Marshaller_nakama_api_Account;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GetUsersRequest> __Marshaller_nakama_api_GetUsersRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<Users> __Marshaller_nakama_api_Users;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GetSubscriptionRequest> __Marshaller_nakama_api_GetSubscriptionRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidatedSubscription> __Marshaller_nakama_api_ValidatedSubscription;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<MatchmakerStats> __Marshaller_nakama_api_MatchmakerStats;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ImportFacebookFriendsRequest> __Marshaller_nakama_api_ImportFacebookFriendsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ImportSteamFriendsRequest> __Marshaller_nakama_api_ImportSteamFriendsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<JoinGroupRequest> __Marshaller_nakama_api_JoinGroupRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<JoinTournamentRequest> __Marshaller_nakama_api_JoinTournamentRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<KickGroupUsersRequest> __Marshaller_nakama_api_KickGroupUsersRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<LeaveGroupRequest> __Marshaller_nakama_api_LeaveGroupRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountApple> __Marshaller_nakama_api_AccountApple;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountCustom> __Marshaller_nakama_api_AccountCustom;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountDevice> __Marshaller_nakama_api_AccountDevice;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountEmail> __Marshaller_nakama_api_AccountEmail;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<LinkFacebookRequest> __Marshaller_nakama_api_LinkFacebookRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountFacebookInstantGame> __Marshaller_nakama_api_AccountFacebookInstantGame;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountGameCenter> __Marshaller_nakama_api_AccountGameCenter;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountGoogle> __Marshaller_nakama_api_AccountGoogle;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<LinkSteamRequest> __Marshaller_nakama_api_LinkSteamRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListChannelMessagesRequest> __Marshaller_nakama_api_ListChannelMessagesRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ChannelMessageList> __Marshaller_nakama_api_ChannelMessageList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListFriendsRequest> __Marshaller_nakama_api_ListFriendsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<FriendList> __Marshaller_nakama_api_FriendList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListFriendsOfFriendsRequest> __Marshaller_nakama_api_ListFriendsOfFriendsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<FriendsOfFriendsList> __Marshaller_nakama_api_FriendsOfFriendsList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListGroupsRequest> __Marshaller_nakama_api_ListGroupsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GroupList> __Marshaller_nakama_api_GroupList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListGroupUsersRequest> __Marshaller_nakama_api_ListGroupUsersRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GroupUserList> __Marshaller_nakama_api_GroupUserList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListLeaderboardRecordsRequest> __Marshaller_nakama_api_ListLeaderboardRecordsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<LeaderboardRecordList> __Marshaller_nakama_api_LeaderboardRecordList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListLeaderboardRecordsAroundOwnerRequest> __Marshaller_nakama_api_ListLeaderboardRecordsAroundOwnerRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListMatchesRequest> __Marshaller_nakama_api_ListMatchesRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<MatchList> __Marshaller_nakama_api_MatchList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListNotificationsRequest> __Marshaller_nakama_api_ListNotificationsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<NotificationList> __Marshaller_nakama_api_NotificationList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListStorageObjectsRequest> __Marshaller_nakama_api_ListStorageObjectsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<StorageObjectList> __Marshaller_nakama_api_StorageObjectList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListSubscriptionsRequest> __Marshaller_nakama_api_ListSubscriptionsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<SubscriptionList> __Marshaller_nakama_api_SubscriptionList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListTournamentsRequest> __Marshaller_nakama_api_ListTournamentsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<TournamentList> __Marshaller_nakama_api_TournamentList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListTournamentRecordsRequest> __Marshaller_nakama_api_ListTournamentRecordsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<TournamentRecordList> __Marshaller_nakama_api_TournamentRecordList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListTournamentRecordsAroundOwnerRequest> __Marshaller_nakama_api_ListTournamentRecordsAroundOwnerRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ListUserGroupsRequest> __Marshaller_nakama_api_ListUserGroupsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<UserGroupList> __Marshaller_nakama_api_UserGroupList;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<PromoteGroupUsersRequest> __Marshaller_nakama_api_PromoteGroupUsersRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DemoteGroupUsersRequest> __Marshaller_nakama_api_DemoteGroupUsersRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ReadStorageObjectsRequest> __Marshaller_nakama_api_ReadStorageObjectsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<StorageObjects> __Marshaller_nakama_api_StorageObjects;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<Rpc> __Marshaller_nakama_api_Rpc;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountFacebook> __Marshaller_nakama_api_AccountFacebook;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountSteam> __Marshaller_nakama_api_AccountSteam;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<UpdateAccountRequest> __Marshaller_nakama_api_UpdateAccountRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<UpdateGroupRequest> __Marshaller_nakama_api_UpdateGroupRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidatePurchaseAppleRequest> __Marshaller_nakama_api_ValidatePurchaseAppleRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidatePurchaseResponse> __Marshaller_nakama_api_ValidatePurchaseResponse;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidateSubscriptionAppleRequest> __Marshaller_nakama_api_ValidateSubscriptionAppleRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidateSubscriptionResponse> __Marshaller_nakama_api_ValidateSubscriptionResponse;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidatePurchaseGoogleRequest> __Marshaller_nakama_api_ValidatePurchaseGoogleRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidateSubscriptionGoogleRequest> __Marshaller_nakama_api_ValidateSubscriptionGoogleRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidatePurchaseHuaweiRequest> __Marshaller_nakama_api_ValidatePurchaseHuaweiRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ValidatePurchaseFacebookInstantRequest> __Marshaller_nakama_api_ValidatePurchaseFacebookInstantRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<WriteLeaderboardRecordRequest> __Marshaller_nakama_api_WriteLeaderboardRecordRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<LeaderboardRecord> __Marshaller_nakama_api_LeaderboardRecord;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<WriteStorageObjectsRequest> __Marshaller_nakama_api_WriteStorageObjectsRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<StorageObjectAcks> __Marshaller_nakama_api_StorageObjectAcks;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<WriteTournamentRecordRequest> __Marshaller_nakama_api_WriteTournamentRecordRequest;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AddFriendsRequest, Empty> __Method_AddFriends;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AddGroupUsersRequest, Empty> __Method_AddGroupUsers;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<SessionRefreshRequest, Session> __Method_SessionRefresh;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<SessionLogoutRequest, Empty> __Method_SessionLogout;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateAppleRequest, Session> __Method_AuthenticateApple;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateCustomRequest, Session> __Method_AuthenticateCustom;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateDeviceRequest, Session> __Method_AuthenticateDevice;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateEmailRequest, Session> __Method_AuthenticateEmail;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateFacebookRequest, Session> __Method_AuthenticateFacebook;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateFacebookInstantGameRequest, Session> __Method_AuthenticateFacebookInstantGame;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateGameCenterRequest, Session> __Method_AuthenticateGameCenter;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateGoogleRequest, Session> __Method_AuthenticateGoogle;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AuthenticateSteamRequest, Session> __Method_AuthenticateSteam;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<BanGroupUsersRequest, Empty> __Method_BanGroupUsers;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<BlockFriendsRequest, Empty> __Method_BlockFriends;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<CreateGroupRequest, Group> __Method_CreateGroup;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<Empty, Empty> __Method_DeleteAccount;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DeleteFriendsRequest, Empty> __Method_DeleteFriends;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DeleteGroupRequest, Empty> __Method_DeleteGroup;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DeleteLeaderboardRecordRequest, Empty> __Method_DeleteLeaderboardRecord;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DeleteNotificationsRequest, Empty> __Method_DeleteNotifications;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DeleteTournamentRecordRequest, Empty> __Method_DeleteTournamentRecord;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DeleteStorageObjectsRequest, Empty> __Method_DeleteStorageObjects;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<Event, Empty> __Method_Event;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<Empty, Account> __Method_GetAccount;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<GetUsersRequest, Users> __Method_GetUsers;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<GetSubscriptionRequest, ValidatedSubscription> __Method_GetSubscription;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<Empty, MatchmakerStats> __Method_GetMatchmakerStats;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<Empty, Empty> __Method_Healthcheck;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ImportFacebookFriendsRequest, Empty> __Method_ImportFacebookFriends;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ImportSteamFriendsRequest, Empty> __Method_ImportSteamFriends;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<JoinGroupRequest, Empty> __Method_JoinGroup;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<JoinTournamentRequest, Empty> __Method_JoinTournament;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<KickGroupUsersRequest, Empty> __Method_KickGroupUsers;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<LeaveGroupRequest, Empty> __Method_LeaveGroup;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountApple, Empty> __Method_LinkApple;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountCustom, Empty> __Method_LinkCustom;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountDevice, Empty> __Method_LinkDevice;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountEmail, Empty> __Method_LinkEmail;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<LinkFacebookRequest, Empty> __Method_LinkFacebook;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountFacebookInstantGame, Empty> __Method_LinkFacebookInstantGame;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountGameCenter, Empty> __Method_LinkGameCenter;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountGoogle, Empty> __Method_LinkGoogle;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<LinkSteamRequest, Empty> __Method_LinkSteam;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListChannelMessagesRequest, ChannelMessageList> __Method_ListChannelMessages;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListFriendsRequest, FriendList> __Method_ListFriends;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListFriendsOfFriendsRequest, FriendsOfFriendsList> __Method_ListFriendsOfFriends;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListGroupsRequest, GroupList> __Method_ListGroups;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListGroupUsersRequest, GroupUserList> __Method_ListGroupUsers;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListLeaderboardRecordsRequest, LeaderboardRecordList> __Method_ListLeaderboardRecords;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListLeaderboardRecordsAroundOwnerRequest, LeaderboardRecordList> __Method_ListLeaderboardRecordsAroundOwner;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListMatchesRequest, MatchList> __Method_ListMatches;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListNotificationsRequest, NotificationList> __Method_ListNotifications;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListStorageObjectsRequest, StorageObjectList> __Method_ListStorageObjects;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListSubscriptionsRequest, SubscriptionList> __Method_ListSubscriptions;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListTournamentsRequest, TournamentList> __Method_ListTournaments;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListTournamentRecordsRequest, TournamentRecordList> __Method_ListTournamentRecords;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListTournamentRecordsAroundOwnerRequest, TournamentRecordList> __Method_ListTournamentRecordsAroundOwner;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ListUserGroupsRequest, UserGroupList> __Method_ListUserGroups;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<PromoteGroupUsersRequest, Empty> __Method_PromoteGroupUsers;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DemoteGroupUsersRequest, Empty> __Method_DemoteGroupUsers;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ReadStorageObjectsRequest, StorageObjects> __Method_ReadStorageObjects;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<Rpc, Rpc> __Method_RpcFunc;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountApple, Empty> __Method_UnlinkApple;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountCustom, Empty> __Method_UnlinkCustom;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountDevice, Empty> __Method_UnlinkDevice;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountEmail, Empty> __Method_UnlinkEmail;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountFacebook, Empty> __Method_UnlinkFacebook;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountFacebookInstantGame, Empty> __Method_UnlinkFacebookInstantGame;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountGameCenter, Empty> __Method_UnlinkGameCenter;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountGoogle, Empty> __Method_UnlinkGoogle;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountSteam, Empty> __Method_UnlinkSteam;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<UpdateAccountRequest, Empty> __Method_UpdateAccount;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<UpdateGroupRequest, Empty> __Method_UpdateGroup;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ValidatePurchaseAppleRequest, ValidatePurchaseResponse> __Method_ValidatePurchaseApple;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ValidateSubscriptionAppleRequest, ValidateSubscriptionResponse> __Method_ValidateSubscriptionApple;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ValidatePurchaseGoogleRequest, ValidatePurchaseResponse> __Method_ValidatePurchaseGoogle;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ValidateSubscriptionGoogleRequest, ValidateSubscriptionResponse> __Method_ValidateSubscriptionGoogle;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ValidatePurchaseHuaweiRequest, ValidatePurchaseResponse> __Method_ValidatePurchaseHuawei;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ValidatePurchaseFacebookInstantRequest, ValidatePurchaseResponse> __Method_ValidatePurchaseFacebookInstant;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<WriteLeaderboardRecordRequest, LeaderboardRecord> __Method_WriteLeaderboardRecord;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<WriteStorageObjectsRequest, StorageObjectAcks> __Method_WriteStorageObjects;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<WriteTournamentRecordRequest, LeaderboardRecord> __Method_WriteTournamentRecord;

	public static ServiceDescriptor Descriptor => null;

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context)
	{
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage<T>(DeserializationContext context, MessageParser<T> parser) where T : IMessage<T>
	{
		return default;
	}
}
