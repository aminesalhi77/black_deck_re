using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public class DeleteLettersRequest : BaseRequest<DeleteLettersRequest, DeleteLettersRequestResult>
{
	public IReadOnlyList<ulong> LettersIds;

	[JsonConstructor]
	public DeleteLettersRequest()
	{
	}

	public DeleteLettersRequest(IReadOnlyList<ulong> lettersIds)
	{
	}
}
