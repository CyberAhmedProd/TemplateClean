namespace Ged.Domain.Entities;

public class Folder : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int? ParentFolderId { get; private set; }
    
    public Folder? ParentFolder { get; set; }
    public ICollection<Folder> SubFolders { get; set; } = new List<Folder>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();

    private Folder() { }

    public Folder(string name, string description, int? parentFolderId = null)
    {
        SetName(name);
        Description = description;
        ParentFolderId = parentFolderId;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Folder name cannot be empty");
        Name = name;
    }

    public void UpdateDescription(string description)
    {
        Description = description ?? string.Empty;
    }
}
