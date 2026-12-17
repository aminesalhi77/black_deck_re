namespace System.ComponentModel;

public interface IEditableObject
{

	public void BeginEdit() { }

	public void CancelEdit() { }

	public void EndEdit() { }

}

