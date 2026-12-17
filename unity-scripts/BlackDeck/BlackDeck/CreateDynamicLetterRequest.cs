using System;

namespace BlackDeck;

public class CreateDynamicLetterRequest : BaseRequest<CreateDynamicLetterRequest, CreteDynamicLetterResult>, IHasSourceData
{
	public int Gems;

	public int Coins;

	public string LetterId;

	public string DynamicId;

	public DateTime Time;

	public MailLetterConfig LetterConfig;

	public SourceData Source { get; set; }
}
