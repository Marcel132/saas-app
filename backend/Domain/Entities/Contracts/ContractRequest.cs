using backend.Domain.Constants;
using backend.Domain.Entities.Enum;

namespace backend.Domain.Entities;

public class ContractRequest
{
  public long Id { get; private set; }
  public long AssignmentId { get; private set; }
  public string Title { get; private set; } = string.Empty;
  public string Url { get; private set; } = string.Empty;
  public string Scope { get; private set; } = string.Empty;
  public string Credentials { get; private set; } = string.Empty;
  public ContractRequestStatus Status { get; private set; }
  public DateOnly Deadline { get; private set; }
  public bool IsActive { get; private set; }

  private ContractRequest() { } // EF

  public ContractAssignment ContractAssignment { get; private set; } = null!;

  public ContractRequest(long assignmentId, string title, string url, string scope, string credentials, DateOnly deadline)
  {
    if (assignmentId <= 0)
      throw new ValueOutOfRangeAppException("Assignment ID must have value greater than 0");

    if (!IsArgumentValid(title, MaxLengths.Contracts.ContractRequest.Title))
      throw new BadRequestAppException($"Tytuł nie może być pusty oraz dłuższy niż {MaxLengths.Contracts.ContractRequest.Title}");

    if (!IsArgumentValid(scope, MaxLengths.Contracts.ContractRequest.Scope))
      throw new BadRequestAppException($"Scope nie może być pusty oraz dłuższy niż {MaxLengths.Contracts.ContractRequest.Scope}");

    if (!IsArgumentValid(credentials, DomainRules.ContractRequest.MaxCredentialsPlainTextLength))
      throw new BadRequestAppException($"Creds nie może być pusty oraz dłuższy niż {DomainRules.ContractRequest.MaxCredentialsPlainTextLength}");

    var trimmedUrl = url?.Trim() ?? string.Empty;
    if (!IsValidUrl(trimmedUrl) || trimmedUrl.Length > MaxLengths.Contracts.ContractRequest.Url)
      throw new BadRequestAppException($"Url musi być w prawidłowym formacie oraz nie może przekraczać {MaxLengths.Contracts.ContractRequest.Url} liter");


    var minimumDeadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7));
    if (deadline < minimumDeadline)
      throw new BadRequestAppException("Deadline musi być większy niż 7 dni");

    Deadline = deadline;
    AssignmentId = assignmentId;
    Title = title.Trim();
    Url = trimmedUrl;
    Scope = scope.Trim();
    Credentials = credentials.Trim();
    Status = ContractRequestStatus.Created;
    IsActive = true;
  }

  // TODO: Add logic 
  public void StartRequest()
  {
    EnsureDeadlineIsValid();

    ChangeStatus(ContractRequestStatus.Testing);
  }

  public void SubmitRequest()
  {
    EnsureDeadlineIsValid();

    ChangeStatus(ContractRequestStatus.ReportSubmitted);
  }

  public void CompleteRequest()
  {
    ChangeStatus(ContractRequestStatus.Completed);
  }

  public void Deactivate()
  {
    EnsureIsActive();

    IsActive = false;
  }

  public void ChangeDeadline(DateOnly newDeadline)
  {
    EnsureIsActive();

    if (Status is ContractRequestStatus.Completed or ContractRequestStatus.ReportSubmitted)
      throw new BadRequestAppException("Nie można zmienić terminu dla już przesłanego / zakończonego zgłoszenia");

    if (newDeadline <= Deadline)
      throw new BadRequestAppException("Nowy termin musi być późniejszy niż obecny");

    if (newDeadline <= DateOnly.FromDateTime(DateTime.UtcNow))
      throw new BadRequestAppException("Nowy termin musi być datą przyszłą");

    Deadline = newDeadline;
  }

  private void EnsureIsActive()
  {
    if (!IsActive)
      throw new BadRequestAppException("Nie można operować na nieaktywnym zgłoszeniu");
  }
  private void EnsureDeadlineIsValid()
  {
    EnsureIsActive();

    if (Deadline < DateOnly.FromDateTime(DateTime.UtcNow))
      throw new BadRequestAppException("Nie można zmienić statusu po czasie!");
  }

  private void ChangeStatus(ContractRequestStatus newStatus)
  {
    EnsureIsActive();

    if (!CanModifyStatus(newStatus))
      throw new BadRequestAppException($"Nie można zmienić statusu z {Status} na {newStatus}");
    Status = newStatus;
  }
  private bool CanModifyStatus(ContractRequestStatus newStatus) => Status switch
  {
    ContractRequestStatus.Created => newStatus == ContractRequestStatus.Testing,
    ContractRequestStatus.Testing => newStatus == ContractRequestStatus.ReportSubmitted,
    ContractRequestStatus.ReportSubmitted => newStatus == ContractRequestStatus.Completed,
    _ => false
  };

  private static bool IsValidUrl(string? url)
  {
    if (string.IsNullOrWhiteSpace(url))
      return false;

    return Uri.TryCreate(url, UriKind.Absolute, out var uri)
      && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
  }

  private static bool IsArgumentValid(string? value, int maxValue) =>
    !string.IsNullOrWhiteSpace(value) &&
    value.Trim().Length <= maxValue;
}