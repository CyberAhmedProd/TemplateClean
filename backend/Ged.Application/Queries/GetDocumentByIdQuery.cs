using Ged.Application.DTOs;
using MediatR;

namespace Ged.Application.Queries;

public record GetDocumentByIdQuery(int Id) : IRequest<DocumentDto?>;
