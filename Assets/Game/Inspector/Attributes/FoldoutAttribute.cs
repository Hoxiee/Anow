using UnityEngine;

public class FoldoutAttribute : PropertyAttribute
{
    public readonly string Name;
    public readonly bool FoldEverything;
    public readonly bool ReadOnly;
    public readonly bool Styled;

    /// <summary>Adds the property to the specified foldout group.</summary>
    /// <param name="name">Name of the foldout group.</param>
    /// <param name="foldEverything">Toggle to put all properties to the specified group</param>
    /// <param name="readOnly">Toggle to put all properties to the specified group</param>
    /// <param name="styled">Toggle to stylize foldout group</param>
    public FoldoutAttribute(string name, bool foldEverything = true, bool readOnly = false, bool styled = true)
    {
        Name = name;
        FoldEverything = foldEverything;
        ReadOnly = readOnly;
        Styled = styled;
    }
}
