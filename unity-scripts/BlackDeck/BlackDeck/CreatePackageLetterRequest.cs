using System;

namespace BlackDeck;

public class CreatePackageLetterRequest : BaseRequest<CreatePackageLetterRequest, CretePackageLetterResult>, IHasSourceData
{
	public string LetterId;

	public string PackageId;

	public DateTime Time;

	public MailLetterConfig LetterConfig;

	public SourceData Source { get; set; }
}
