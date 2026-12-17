namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SoulStatic : BaseElement
{
	[SerializeField]
	private ResourceView resourceView; //Field offset: 0x30
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x38
	[SerializeField]
	protected ParticlePlay appendFx; //Field offset: 0x40
	private ResourceType _resourceType; //Field offset: 0x48

	public ResourceType ResourceType
	{
		 get { } //Length: 8
	}

	public SoulStatic() { }

	public ResourceType get_ResourceType() { }

	public void PlayAnimation() { }

	public virtual void ResetElement() { }

	public void Setup(IResourceItem resource, int amount = -1) { }

}

