using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public class LoadMailConfigRequest : BaseRequest<LoadMailConfigRequest, LoadMailConfigRequestResult>
{
	public MailConfig MailConfig;

	public Version MigrateVersion;

	public List<MailLetterConfig> BackendMails;

	[JsonConstructor]
	public LoadMailConfigRequest()
	{
	}

	public LoadMailConfigRequest(MailConfig mailConfig, Version migrateVersion, List<MailLetterConfig> backendMails)
	{
	}
}
