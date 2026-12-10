using MixFlowWebApp.DTOs.SessionDTOs;
using MixFlowWebApp.Models;

namespace MixFlowWebApp.Interfaces.Services
{
    public interface ISessionService
    {
        Task<Session> CreateSessionAsync(int organizerId, Session session);
        Task<Session?> GetSessionByIdAsync(int sessionId);
        Task<Session?> GetSessionByPublicCodeAsync(string publicCode);
        Task<List<Session>> GetOrganizerSessionsAsync(int organizerId);
        Task<Session?> GetActiveSessionByOrganizerAsync(int organizerId);
        Task<bool> EndSessionAsync(int sessionId);
    }
}