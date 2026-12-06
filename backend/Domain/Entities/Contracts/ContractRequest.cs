using backend.Domain.Entities.Enum;
using MaxValues = backend.Domain.Constants.ContractRequestMaxLengths;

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

    if(IsArgumentValid(title, MaxValues.Title))
      throw new BadRequestAppException($"Tytuł nie może być pusty oraz dłuższy niż {MaxValues.Title}");

    if(IsArgumentValid(scope, MaxValues.Scope))
      throw new BadRequestAppException($"Scope nie może być pusty oraz dłuższy niż {MaxValues.Scope}");

    if(IsArgumentValid(credentials, MaxValues.Credentials))
      throw new BadRequestAppException($"Creds nie może być pusty oraz dłuższy niż {MaxValues.Credentials}");

    if(!IsValidUrl(url) || url.Trim().Length > MaxValues.Url)
      throw new BadRequestAppException($"Url musi być w prawidłowym formacie oraz nie może przekraczać {MaxValues.Url} liter");


    var minimumDeadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7));
    if (deadline < minimumDeadline)
      throw new BadRequestAppException("Deadline musi być większy niż 7 dni");

    Deadline = deadline;
    AssignmentId = assignmentId;
    Title = title.Trim();
    Url = url.Trim();
    Scope = scope.Trim();
    Credentials = credentials.Trim();
    Status = ContractRequestStatus.Created;
    IsActive = true;
  }

  // TODO: Add logic 
  public void StartRequest()
  {
    ChangeStatus(ContractRequestStatus.Testing);
  }

  public void SubmitRequest()
  {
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

  private void EnsureIsActive()
  {
    if (!IsActive)
      throw new BadRequestAppException("Nie można operować na nieaktywnym zgłoszeniu");
  }
  private void ChangeStatus(ContractRequestStatus newStatus)
  {
    EnsureIsActive();

    if (!CanModifyStatus(newStatus))
      throw new BadRequestAppException();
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

  private static bool IsArgumentValid(string value, int maxValue) => 
    !string.IsNullOrWhiteSpace(value) &&
    value.Trim().Length <= maxValue;
}