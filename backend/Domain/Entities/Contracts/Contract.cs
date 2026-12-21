using backend.Domain.Entities.Records;
using backend.Domain.Entities.Enum;
using backend.Domain.Constants;

namespace backend.Domain.Entities;

public class Contract
{
  public long Id { get; private set; }
  public Guid AuthorId { get; private set; }
  public string Title { get; private set; } = string.Empty;
  public string Description { get; private set; } = string.Empty;
  public decimal PricePerRequest { get; private set; }
  public int MaxRequests { get; private set; }
  public decimal MaxBudget => decimal.Round(MaxRequests * PricePerRequest, 2);
  public ContractStatus Status { get; private set; }
  public bool IsFunded { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime? UpdatedAt { get; private set; }
  public DateOnly RecruitmentDeadline { get; private set; }

  private Contract() { } // EF

  private readonly List<ContractApplication> _applications = [];
  private readonly List<ContractAssignment> _assignments = [];

  public IReadOnlyCollection<ContractApplication> Applications
      => _applications.AsReadOnly();

  public IReadOnlyCollection<ContractAssignment> Assignments
      => _assignments.AsReadOnly();


  public Contract(
    ContractRecord record
  )
  {
    var validated = ValidateData(record);

    AuthorId = validated.AuthorId;
    Title = validated.Title;
    Description = validated.Description;
    PricePerRequest = decimal.Round(validated.PricePerRequest, 2);
    MaxRequests = validated.MaxRequests;
    CreatedAt = DateTime.UtcNow;
    RecruitmentDeadline = validated.RecruitmentDeadline;

    Status = ContractStatus.Open;
  }
  // TODO: Fix logic with fund, starting and changing a contracts
  public void StartContract()
  {
    ChangeStatus(ContractStatus.InProgress);
    // TODO: Uncoment this when payments are implemented
    // if(IsFunded == false)
    //   throw new InvalidOperationAppException();
  }
  public void CancelContract()
  {
    ChangeStatus(ContractStatus.Cancelled);
    // Release funds logic would go here
  }
  public void CompleteContract()
  {
    ChangeStatus(ContractStatus.Completed);
    // Release funds logic would go here
  }

  public void UpdateContractDetails(string? title, string? description)
  {
    EnsureCanModifyDetails();

    if (title is null && description is null)
      throw new InvalidOperationAppException("Brak danych do aktualizacji");

    string? newTitle = null;
    if (title is not null)
    {
      var trimmedTitle = title.Trim();
      if (trimmedTitle.Length == 0 || trimmedTitle.Length > MaxLengths.Contracts.Contract.Title)
        throw new BadRequestAppException($"Błędna długość tytułu (1 - {MaxLengths.Contracts.Contract.Title} znaków)");

      newTitle = trimmedTitle;
    }

    string? newDescription = null;
    if (description is not null)
    {
      var trimmedDescription = description.Trim();
      if (trimmedDescription.Length == 0 || trimmedDescription.Length > MaxLengths.Contracts.Contract.Description)
        throw new BadRequestAppException($"Błędna długość opisu (1 - {MaxLengths.Contracts.Contract.Description} znaków)");

      newDescription = trimmedDescription;
    }

    if (newTitle is not null) Title = newTitle;
    if (newDescription is not null) Description = newDescription;
    UpdatedAt = DateTime.UtcNow;
  }
  public void UpdatePrice(decimal newPrice)
  {
    EnsureCanModifyDetails();

    if (newPrice < DomainRules.Contract.MinPricePerReq || newPrice > DomainRules.Contract.MaxPricePerReq)
      throw new ValueOutOfRangeAppException($"Cena wykracza poza zakres {DomainRules.Contract.MinPricePerReq} - {DomainRules.Contract.MaxPricePerReq}");

    PricePerRequest = decimal.Round(newPrice, 2);
    UpdatedAt = DateTime.UtcNow;
  }
  public void UpdateMaxRequests(int newMaxRequests)
  {
    EnsureCanModifyDetails();

    if (newMaxRequests < DomainRules.Contract.MinRequests || newMaxRequests > DomainRules.Contract.MaxRequests)
      throw new ValueOutOfRangeAppException($"Ilość zgłoszeń wykracza poza zakres {DomainRules.Contract.MinRequests} - {DomainRules.Contract.MaxRequests}");

    MaxRequests = newMaxRequests;
    UpdatedAt = DateTime.UtcNow;
  }

  public void ChangeDeadline(DateOnly newDeadline)
  {
    EnsureCanModifyDetails();

    var today = DateOnly.FromDateTime(DateTime.UtcNow);
    if (newDeadline <= today)
      throw new BadRequestAppException("Nowy deadline nie może być mniejszy od dzisiejszej daty");

    RecruitmentDeadline = newDeadline;
    UpdatedAt = DateTime.UtcNow;
  }
  public void MarkAsFunded()
  {
    EnsureCanModifyDetails();

    if (IsFunded)
      throw new InvalidOperationAppException();

    IsFunded = true;
    UpdatedAt = DateTime.UtcNow;
  }
  private void EnsureCanModifyDetails()
  {
    EnsureNotExpired();

    if (Status != ContractStatus.Open)
      throw new BadRequestAppException("Nie można edytować kontraktu");
  }
  private void EnsureNotExpired()
  {
    if (RecruitmentDeadline <= DateOnly.FromDateTime(DateTime.UtcNow))
      throw new BadRequestAppException("Nie możesz edytować kontraktu");
  }
  private void ChangeStatus(ContractStatus newStatus)
  {
    if (!CanModifyStatus(newStatus))
      throw new BadRequestAppException();

    Status = newStatus;
    UpdatedAt = DateTime.UtcNow;
  }
  private bool CanModifyStatus(ContractStatus newStatus) => Status switch
  {
    ContractStatus.Open => newStatus == ContractStatus.InProgress || newStatus == ContractStatus.Cancelled,
    ContractStatus.InProgress => newStatus == ContractStatus.Completed,
    ContractStatus.Completed => false,
    ContractStatus.Cancelled => false,
    _ => false
  };
  private static ContractRecord ValidateData(ContractRecord r)
  {
    if (r.AuthorId == Guid.Empty)
      throw new BadRequestAppException("Guid jest puste");

    if (string.IsNullOrWhiteSpace(r.Title) || string.IsNullOrWhiteSpace(r.Description))
      throw new BadRequestAppException("Tytuł i opis nie mają wartości");

    if (r.Title.Trim().Length > MaxLengths.Contracts.Contract.Title || r.Description.Trim().Length > MaxLengths.Contracts.Contract.Description)
      throw new ValueOutOfRangeAppException("Zbyt długi tytuł lub opis");

    if (r.PricePerRequest < DomainRules.Contract.MinPricePerReq || r.PricePerRequest > DomainRules.Contract.MaxPricePerReq)
      throw new ValueOutOfRangeAppException($"Cena wykracza poza zakres {DomainRules.Contract.MinPricePerReq} - {DomainRules.Contract.MaxPricePerReq}");

    if (r.MaxRequests < DomainRules.Contract.MinRequests || r.MaxRequests > DomainRules.Contract.MaxRequests)
      throw new ValueOutOfRangeAppException($"Ilość zgłoszeń wykracza poza zakres {DomainRules.Contract.MinRequests} - {DomainRules.Contract.MaxRequests}");

    if (r.RecruitmentDeadline <= DateOnly.FromDateTime(DateTime.UtcNow))
      throw new BadRequestAppException("Niepoprawny deadline ogłoszenia");

    return r with
    {
      AuthorId = r.AuthorId,
      Title = r.Title.Trim(),
      Description = r.Description.Trim(),
      PricePerRequest = r.PricePerRequest,
      MaxRequests = r.MaxRequests,
      RecruitmentDeadline = r.RecruitmentDeadline
    };
  }
}