using SupportHub.Business.Common;
using SupportHub.Data.Entities;
using SupportHub.Shared.DTOs;

namespace SupportHub.Business.Interfaces;

public interface ISuperAdminService
{
    Task<ServiceResult> CreateAdminAsync(UserContext superAdmin, CreateAccountDto dto);
    Task<List<ApplicationUser>> GetAdminsAsync();
}
