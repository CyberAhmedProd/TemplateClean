namespace Ged.Domain.Entities;

public class Document : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string FileName { get; private set; } = string.Empty;
    public string FilePath { get; private set; } = string.Empty;
    public long FileSize { get; private set; }
    public string MimeType { get; private set; } = string.Empty;
    public int DocumentTypeId { get; private set; }
    public int FolderId { get; private set; }
    public int UploadedByUserId { get; private set; }
    
    public DocumentType DocumentType { get; set; } = null!;
    public Folder Folder { get; set; } = null!;
    public User UploadedBy { get; set; } = null!;

    private Document() { }

    public Document(string title, string description, string fileName, string filePath, 
                   long fileSize, string mimeType, int documentTypeId, int folderId, int uploadedByUserId)
    {
        SetTitle(title);
        Description = description;
        SetFileName(fileName);
        SetFilePath(filePath);
        FileSize = fileSize;
        MimeType = mimeType;
        DocumentTypeId = documentTypeId;
        FolderId = folderId;
        UploadedByUserId = uploadedByUserId;
    }

    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Document title cannot be empty");
        Title = title;
    }

    public void SetFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name cannot be empty");
        FileName = fileName;
    }

    public void SetFilePath(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty");
        FilePath = filePath;
    }

    public void UpdateDescription(string description)
    {
        Description = description ?? string.Empty;
    }
}
