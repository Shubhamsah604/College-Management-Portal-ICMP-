using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Models.Enums;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Services;

public class AdmissionService : IAdmissionService
{
    private readonly IRepository<Admission> _admissions;
    private readonly IRepository<AdmissionDocument> _documents;
    private readonly IFileStorageService _fileStorage;
    private readonly IActivityLogService _activityLog;

    public AdmissionService(
        IRepository<Admission> admissions,
        IRepository<AdmissionDocument> documents,
        IFileStorageService fileStorage,
        IActivityLogService activityLog)
    {
        _admissions = admissions;
        _documents = documents;
        _fileStorage = fileStorage;
        _activityLog = activityLog;
    }

    public async Task<Admission> SubmitApplicationAsync(AdmissionApplicationViewModel model)
    {
        var applicationNumber = $"ADM-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

        var admission = new Admission
        {
            ApplicationNumber = applicationNumber,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            Phone = model.Phone,
            DateOfBirth = model.DateOfBirth,
            Gender = model.Gender,
            Address = model.Address,
            DepartmentId = model.DepartmentId,
            Program = model.Program,
            PreviousEducation = model.PreviousEducation,
            Status = AdmissionStatus.Pending,
            SubmittedAt = DateTime.UtcNow
        };

        await _admissions.AddAsync(admission);

        await SaveDocumentAsync(admission, model.Transcript, "Transcript");
        await SaveDocumentAsync(admission, model.IdDocument, "ID Document");
        await SaveDocumentAsync(admission, model.Photo, "Photo");

        await _activityLog.LogAsync(null, "Admission Submitted", nameof(Admission), admission.Id, applicationNumber);
        return admission;
    }

    public async Task<PagedResult<Admission>> GetPagedAsync(int page, int pageSize, string? search, AdmissionStatus? status)
    {
        var query = _admissions.Query().Include(a => a.Department).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(a =>
                a.ApplicationNumber.Contains(search) ||
                a.FirstName.Contains(search) ||
                a.LastName.Contains(search) ||
                a.Email.Contains(search));
        }

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.SubmittedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Admission>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            SearchTerm = search
        };
    }

    public async Task<Admission?> GetWithDocumentsAsync(int id) =>
        await _admissions.Query().Include(a => a.Department).Include(a => a.Documents)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task ReviewAsync(int id, AdmissionStatus status, string? notes, string reviewerUserId)
    {
        var admission = await _admissions.GetByIdAsync(id) ?? throw new KeyNotFoundException("Admission not found.");
        admission.Status = status;
        admission.ReviewNotes = notes;
        admission.ReviewedByUserId = reviewerUserId;
        admission.ReviewedAt = DateTime.UtcNow;
        _admissions.Update(admission);
        await _activityLog.LogAsync(reviewerUserId, $"Admission {status}", nameof(Admission), id);
    }

    private async Task SaveDocumentAsync(Admission admission, IFormFile? file, string documentType)
    {
        if (file == null || file.Length == 0) return;

        var (path, name) = await _fileStorage.SaveFileAsync(file, "admissions");
        await _documents.AddAsync(new AdmissionDocument
        {
            Admission = admission,
            DocumentType = documentType,
            FileName = name,
            FilePath = path,
            ContentType = file.ContentType,
            FileSize = file.Length
        });
    }
}
