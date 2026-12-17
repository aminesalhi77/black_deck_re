using System.Runtime.Serialization;

namespace Nakama;

internal class WebSocketMessageEnvelope
{
	[DataMember(Name = "cid")]
	[Preserve]
	public string Cid { get; set; }

	[Preserve]
	[DataMember(Name = "channel")]
	public Channel Channel { get; set; }

	[Preserve]
	[DataMember(Name = "channel_join")]
	public ChannelJoinMessage ChannelJoin { get; set; }

	[Preserve]
	[DataMember(Name = "channel_leave")]
	public ChannelLeaveMessage ChannelLeave { get; set; }

	[Preserve]
	[DataMember(Name = "channel_message")]
	public ApiChannelMessage ChannelMessage { get; set; }

	[Preserve]
	[DataMember(Name = "channel_message_ack")]
	public ChannelMessageAck ChannelMessageAck { get; set; }

	[DataMember(Name = "channel_message_remove")]
	[Preserve]
	public ChannelRemoveMessage ChannelMessageRemove { get; set; }

	[DataMember(Name = "channel_message_send")]
	[Preserve]
	public ChannelSendMessage ChannelMessageSend { get; set; }

	[Preserve]
	[DataMember(Name = "channel_message_update")]
	public ChannelUpdateMessage ChannelMessageUpdate { get; set; }

	[DataMember(Name = "channel_presence_event")]
	[Preserve]
	public ChannelPresenceEvent ChannelPresenceEvent { get; set; }

	[DataMember(Name = "error")]
	[Preserve]
	public WebSocketErrorMessage Error { get; set; }

	[DataMember(Name = "matchmaker_add")]
	[Preserve]
	public MatchmakerAddMessage MatchmakerAdd { get; set; }

	[DataMember(Name = "matchmaker_matched")]
	[Preserve]
	public MatchmakerMatched MatchmakerMatched { get; set; }

	[DataMember(Name = "matchmaker_remove")]
	[Preserve]
	public MatchmakerRemoveMessage MatchmakerRemove { get; set; }

	[DataMember(Name = "matchmaker_ticket")]
	[Preserve]
	public MatchmakerTicket MatchmakerTicket { get; set; }

	[Preserve]
	[DataMember(Name = "match")]
	public Match Match { get; set; }

	[Preserve]
	[DataMember(Name = "match_create")]
	public MatchCreateMessage MatchCreate { get; set; }

	[Preserve]
	[DataMember(Name = "match_join")]
	public MatchJoinMessage MatchJoin { get; set; }

	[Preserve]
	[DataMember(Name = "match_leave")]
	public MatchLeaveMessage MatchLeave { get; set; }

	[DataMember(Name = "match_presence_event")]
	[Preserve]
	public MatchPresenceEvent MatchPresenceEvent { get; set; }

	[Preserve]
	[DataMember(Name = "match_data")]
	public MatchState MatchState { get; set; }

	[Preserve]
	[DataMember(Name = "match_data_send")]
	public MatchSendMessage MatchStateSend { get; set; }

	[DataMember(Name = "notifications")]
	[Preserve]
	public ApiNotificationList NotificationList { get; set; }

	[DataMember(Name = "rpc")]
	[Preserve]
	public ApiRpc Rpc { get; set; }

	[Preserve]
	[DataMember(Name = "status")]
	public Status Status { get; set; }

	[DataMember(Name = "status_follow")]
	[Preserve]
	public StatusFollowMessage StatusFollow { get; set; }

	[Preserve]
	[DataMember(Name = "status_presence_event")]
	public StatusPresenceEvent StatusPresenceEvent { get; set; }

	[Preserve]
	[DataMember(Name = "status_unfollow")]
	public StatusUnfollowMessage StatusUnfollow { get; set; }

	[Preserve]
	[DataMember(Name = "status_update")]
	public StatusUpdateMessage StatusUpdate { get; set; }

	[DataMember(Name = "stream_presence_event")]
	[Preserve]
	public StreamPresenceEvent StreamPresenceEvent { get; set; }

	[DataMember(Name = "stream_data")]
	[Preserve]
	public StreamState StreamState { get; set; }

	[DataMember(Name = "party")]
	[Preserve]
	public Party Party { get; set; }

	[DataMember(Name = "party_create")]
	[Preserve]
	public PartyCreate PartyCreate { get; set; }

	[DataMember(Name = "party_join")]
	[Preserve]
	public PartyJoin PartyJoin { get; set; }

	[Preserve]
	[DataMember(Name = "party_leave")]
	public PartyLeave PartyLeave { get; set; }

	[Preserve]
	[DataMember(Name = "party_promote")]
	public PartyPromote PartyPromote { get; set; }

	[Preserve]
	[DataMember(Name = "party_leader")]
	public PartyLeader PartyLeader { get; set; }

	[DataMember(Name = "party_accept")]
	[Preserve]
	public PartyAccept PartyAccept { get; set; }

	[DataMember(Name = "party_remove")]
	[Preserve]
	public PartyMemberRemove PartyMemberRemove { get; set; }

	[DataMember(Name = "party_close")]
	[Preserve]
	public PartyClose PartyClose { get; set; }

	[DataMember(Name = "party_join_request_list")]
	[Preserve]
	public PartyJoinRequestList PartyJoinRequestList { get; set; }

	[Preserve]
	[DataMember(Name = "party_join_request")]
	public PartyJoinRequest PartyJoinRequest { get; set; }

	[Preserve]
	[DataMember(Name = "party_matchmaker_add")]
	public PartyMatchmakerAdd PartyMatchmakerAdd { get; set; }

	[Preserve]
	[DataMember(Name = "party_matchmaker_remove")]
	public PartyMatchmakerRemove PartyMatchmakerRemove { get; set; }

	[Preserve]
	[DataMember(Name = "party_matchmaker_ticket")]
	public PartyMatchmakerTicket PartyMatchmakerTicket { get; set; }

	[DataMember(Name = "party_data")]
	[Preserve]
	public PartyData PartyData { get; set; }

	[Preserve]
	[DataMember(Name = "party_data_send")]
	public PartyDataSend PartyDataSend { get; set; }

	[DataMember(Name = "party_presence_event")]
	[Preserve]
	public PartyPresenceEvent PartyPresenceEvent { get; set; }

	public override string ToString()
	{
		return null;
	}
}
