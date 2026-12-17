using System.Collections.Generic;

namespace BlackDeck;

public sealed class PartialLoadProfileRequest : BaseRequest<PartialLoadProfileRequest, PartialLoadProfileResult>
{
	public Dictionary<string, string> PartialRemoteData;

	public override bool IsForced => false;
}
