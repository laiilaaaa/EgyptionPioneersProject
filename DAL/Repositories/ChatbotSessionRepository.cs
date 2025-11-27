using EgyptionPioneersProject.Data;
using EgyptionPioneersProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyptionPioneersProject.Repositories
{
    public interface IChatbotSessionRepository : IRepository<ChatbotSession>
    {
        Task<List<ChatbotSession>> GetByPatientIdAsync(int patientId);
    }

    public class ChatbotSessionRepository : Repository<ChatbotSession>, IChatbotSessionRepository
    {
        public ChatbotSessionRepository(AppDbContext context) : base(context) { }

        public async Task<List<ChatbotSession>> GetByPatientIdAsync(int patientId)
            => await _dbSet.Where(c => c.P_Id == patientId).ToListAsync();
    }

}
