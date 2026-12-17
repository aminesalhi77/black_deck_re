namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class LocalizationBootstrap : MonoBehaviour
{
	[SerializeField]
	private TableReference _localizationTable; //Field offset: 0x20
	[SerializeField]
	private LocalizationSheet _builtInLocalizationSheet; //Field offset: 0x40
	[Nullable(2)]
	private ILocalization _localization; //Field offset: 0x48

	public LocalizationBootstrap() { }

	private void Awake() { }

	private ILocalization CreateLocalization() { }

	public ILocalization GetLocalization() { }

}

