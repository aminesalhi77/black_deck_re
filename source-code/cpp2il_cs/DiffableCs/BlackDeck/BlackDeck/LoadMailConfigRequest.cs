namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class LoadMailConfigRequest : BaseRequest<LoadMailConfigRequest, LoadMailConfigRequestResult>
{
	public MailConfig MailConfig; //Field offset: 0x48
	public Version MigrateVersion; //Field offset: 0x50
	public List<MailLetterConfig> BackendMails; //Field offset: 0x58

	[JsonConstructor]
	public LoadMailConfigRequest() { }

	public LoadMailConfigRequest(MailConfig mailConfig, Version migrateVersion, List<MailLetterConfig> backendMails) { }

}

