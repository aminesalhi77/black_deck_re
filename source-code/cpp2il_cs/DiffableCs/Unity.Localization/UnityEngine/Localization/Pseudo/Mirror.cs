namespace UnityEngine.Localization.Pseudo;

public class Mirror : IPseudoLocalizationMethod
{

	public Mirror() { }

	[NullableContext(1)]
	private void MirrorFragment(WritableMessageFragment writableMessageFragment) { }

	[NullableContext(1)]
	public override void Transform(Message message) { }

}

