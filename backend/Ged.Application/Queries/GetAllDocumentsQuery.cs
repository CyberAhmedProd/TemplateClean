using Ged.Application.DTOs;
using MediatR;

namespace Ged.Application.Queries;

public record GetAllDocumentsQuery : IRequest<IEnumerable<DocumentDto>>;
