using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Reports.Dto;

namespace backend.Application.Features.Reports.Queries;

public sealed record GetCompanyReportsQuery(
  Guid UserId
) : IQuery<List<CompanyReportDto>>;