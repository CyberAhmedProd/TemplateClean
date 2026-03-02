using AutoMapper;
using Ged.Application.DTOs;
using Ged.Domain.Entities;
using Ged.Domain.Interfaces;
using MediatR;

namespace Ged.Application.Commands;

public class CreateDocumentCommandHandler : IRequestHandler<CreateDocumentCommand, DocumentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DocumentDto> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = new Document(
            request.Title,
            request.Description,
            request.FileName,
            request.FilePath,
            request.FileSize,
            request.MimeType,
            request.DocumentTypeId,
            request.FolderId,
            request.UploadedByUserId
        );

        await _unitOfWork.Documents.AddAsync(document, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<DocumentDto>(document);
    }
}
