using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Models.Enums;
using ISMTCollegePortal.ViewModels;

namespace ISMTCollegePortal.Services;

public interface IAdmissionService
{
    Task<Admission> SubmitApplicationAsync(AdmissionApplicationViewModel model);
    Task<PagedResult<Admission>> GetPagedAsync(int page, int pageSize, string? search, AdmissionStatus? status);
    Task<Admission?> GetWithDocumentsAsync(int id);
    Task ReviewAsync(int id, AdmissionStatus status, string? notes, string reviewerUserId);
}
