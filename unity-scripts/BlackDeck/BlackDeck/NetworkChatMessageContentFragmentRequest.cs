using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentFragmentRequest
{
	[JsonProperty("current")]
	private int current;

	[JsonProperty("max")]
	private int max;

	[JsonProperty("card_id")]
	private string cardId;

	[JsonProperty("donation_history")]
	private List<UserFragmentsDonationInfo> donationHistory;

	[JsonIgnore]
	public int Current => 0;

	[JsonIgnore]
	public int Max => 0;

	[JsonIgnore]
	public string CardId => null;

	[JsonIgnore]
	public List<UserFragmentsDonationInfo> DonationHistory => null;
}
