using AssetManagement.Data;
using AssetManagement.DataModel;
using System;
using System.Threading.Tasks;

namespace AssetManagement.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateNotification(string message, string actionType, string module)
        {
            var notification = new Notification
            {
                Message = message,
                ActionType = actionType,
                Module = module,
                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }
    }
}
