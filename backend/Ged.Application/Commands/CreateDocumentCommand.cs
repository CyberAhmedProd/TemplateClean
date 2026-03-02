using Ged.Application.DTOs;
using MediatR;

namespace Ged.Application.Commands;

public record CreateDocumentCommand(
    string Title,
    string Description,
    string FileName,
    string FilePath,
    long FileSize,
    string MimeType,
    int DocumentTypeId,
    int FolderId,
    int UploadedByUserId
) : IRequest<DocumentDto>;
