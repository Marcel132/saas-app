using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Reports.Dto;
using backend.Domain.Common;
using backend.Domain.Constants;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Reports.Queries;

public sealed class GetCompanyReportsQueryHandler : IQueryHandler<GetCompanyReportsQuery, List<CompanyReportDto>>
{
  private readonly IReportQueryRepository _repo;

  public GetCompanyReportsQueryHandler(IReportQueryRepository repo)
  {
    _repo = repo;
  }

  public async Task<Result<List<CompanyReportDto>>> HandleAsync(GetCompanyReportsQuery query, CancellationToken ct)
  {
    if(query.UserId == Guid.Empty)
      return Result<List<CompanyReportDto>>.Failure(new Error(
        DomainCodes.Auth.Unauthorized,
        "Błędne dane wejściowe",
        ErrorType.Unauthorized
      ));

    return await _repo.GetCompanyReportsAsync(query.UserId, ct);
  }
}