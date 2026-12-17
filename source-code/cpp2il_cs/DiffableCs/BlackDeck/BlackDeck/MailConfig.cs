namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class MailConfig
{
	public string supportMail; //Field offset: 0x10
	public string subjectSupportMail; //Field offset: 0x18
	public List<MailLetterConfig> letters; //Field offset: 0x20
	public List<MailLetterConfig> loadingLetters; //Field offset: 0x28
	public List<String> disabledLetters; //Field offset: 0x30

	public MailConfig() { }

	public bool IsMailConfigValid() { }

}

