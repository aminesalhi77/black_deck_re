using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface ILocalization
{
	string Language { get; set; }

	event Action LocalizationChanged;

	UniTask LocalizationLoad(string bundleName, CancellationToken token);

	string Localize(string localizationKey);

	string Localize(string localizationKey, params object[] args);

	bool IsHaveLocalize(string keys);

	void InitBuiltInLocalization();

	LocalizationValidationResult ValidateSimple(IEnumerable<string> keys);
}
