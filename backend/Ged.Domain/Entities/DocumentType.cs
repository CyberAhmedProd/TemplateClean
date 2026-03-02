namespace Ged.Domain.Entities;

public class DocumentType : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string AllowedExtensions { get; private set; } = string.Empty;
    
    public ICollection<Document> Documents { get; set; } = new List<Document>();

    private DocumentType() { }

    public DocumentType(string name, string description, string allowedExtensions)
    {
        SetName(name);
        Description = description;
        AllowedExtensions = allowedExtensions;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Document type name cannot be empty");
        Name = name;
    }

    public void UpdateDescription(string description)
    {
        Description = description ?? string.Empty;
    }

    public void SetAllowedExtensions(string extensions)
    {
        AllowedExtensions = extensions ?? string.Empty;
    }
}
