using System.Threading.Tasks;
using GRoo.Models;

namespace GRoo.Services
{
    public interface IRecruitService
    {
        Task<Recruit> CreateAsync(RecruitCreateModel model);
    }
}
