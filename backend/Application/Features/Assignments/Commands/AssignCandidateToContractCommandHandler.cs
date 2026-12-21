using backend.Application.Abstractions.CQRS;
using backend.Domain.Constants;
using backend.Domain.Common;
using backend.Domain.Entities;
using backend.Domain.Interfaces;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Assignments.Commands;

public sealed class AssignCandidateToContractCommandHandler : ICommandHandler<AssignCandidateToContractCommand>
{
  private readonly IAssignmentRepository _assignmentRepository;
  private readonly IUnitOfWork _unitOfWork;

  public AssignCandidateToContractCommandHandler(
    IUnitOfWork unitOfWork,
    IAssignmentRepository assignmentRepository
  )
  {
    _assignmentRepository = assignmentRepository;
    _unitOfWork = unitOfWork;
  }

  public async Task<Result> HandleAsync(AssignCandidateToContractCommand command, CancellationToken ct)
  {
    if (command.ContractId <= 0 || command.DeveloperId == Guid.Empty || command.UserId == Guid.Empty)
      return Result.Failure(new Error(
        DomainCodes.Validation.MissingRequiredField,
        "Błędne dane",
        ErrorType.Validation
      ));

    var activeAssignment = await _assignmentRepository.GetActiveAssignmentByContractIdAsync(command.ContractId, ct);

    if(activeAssignment is not null)
      return Result.Failure(new Error(
        DomainCodes.General.Conflict,
        "Wyłączono możliwość przypisania do tego kontraktu",
        ErrorType.Conflict
      ));

    
    // TODO: Add navigation between ContractAssignment and ContractReport.
    // TODO: Create both entities before SaveChanges() and remove the extra SaveChanges() call.

    var assignment = new ContractAssignment(command.ContractId, command.DeveloperId);
    await _assignmentRepository.AddAssignmentAsync(assignment, ct);

    await _unitOfWork.SaveChangesAsync(ct);

    await _unitOfWork.SaveChangesAsync(ct);

    return Result.Success();
  }
}