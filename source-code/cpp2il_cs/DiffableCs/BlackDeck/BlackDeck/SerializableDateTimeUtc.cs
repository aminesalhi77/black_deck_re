namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SerializableDateTimeUtc : ISerializationCallbackReceiver
{
	private const string Format = "yyyy-MM-ddTHH:mm:ss"; //Field offset: 0x0
	public DateTime Value; //Field offset: 0x10
	[SerializeField]
	private string text; //Field offset: 0x18

	public SerializableDateTimeUtc() { }

	public SerializableDateTimeUtc(DateTime value) { }

	public SerializableDateTimeUtc(string value) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public static SerializableDateTimeUtc op_Implicit(DateTime value) { }

	private void Set(DateTime value) { }

	public virtual string ToString() { }

}

