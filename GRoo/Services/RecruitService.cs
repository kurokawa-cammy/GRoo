using System;
using System.Threading.Tasks;
using GRoo.Data;
using GRoo.Models;

namespace GRoo.Services
{
    public class RecruitService : IRecruitService
    {
        private readonly AppDbContext _context;

        public RecruitService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Recruit> CreateAsync(RecruitCreateModel model)
        {
            var entity = new Recruit
            {
                Title = model.Title,
                Description = model.Description,
                Location = model.Location,
                EventDate = model.EventDate,
                Capacity = model.Capacity,
                ContactEmail = model.ContactEmail,
                CreatedAt = DateTime.UtcNow
            };

            _context.Recruits.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }
    }
}
