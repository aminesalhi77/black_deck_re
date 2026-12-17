namespace UnityEngine.Localization.Metadata;

[Metadata]
[Nullable(0)]
[NullableContext(1)]
public class Comment : IMetadata
{
	[SerializeField]
	[TextArea(1, 2147483647)]
	private string m_CommentText; //Field offset: 0x10

	public string CommentText
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Comment() { }

	public string get_CommentText() { }

	public void set_CommentText(string value) { }

	public virtual string ToString() { }

}

