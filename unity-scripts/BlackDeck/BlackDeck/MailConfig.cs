using System;
using System.Collections.Generic;

namespace BlackDeck;

[Serializable]
public class MailConfig
{
	public string supportMail;

	public string subjectSupportMail;

	public List<MailLetterConfig> letters;

	public List<MailLetterConfig> loadingLetters;

	public List<string> disabledLetters;

	public bool IsMailConfigValid()
	{
		return false;
	}
}
