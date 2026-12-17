using System;

namespace BlackDeck;

public sealed class UseTemporaryResourceRequest : BaseRequest<UseTemporaryResourceRequest, UseTemporaryResourceResult>
{
	public DateTime TimeNow;

	public ConfigEnums.ResourceType Type;

	public int Amount;
}
