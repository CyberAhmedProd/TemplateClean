using AutoMapper;
using Ged.Application.DTOs;
using Ged.Domain.Interfaces;
using MediatR;

namespace Ged.Application.Queries;

public class GetAllDocumentsQueryHandler : IRequestHandler<GetAllDocumentsQuery, IEnumerable<DocumentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllDocumentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DocumentDto>> Handle(GetAllDocumentsQuery request, CancellationToken cancellationToken)
    {
        var documents = await _unitOfWork.Documents.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }
}
