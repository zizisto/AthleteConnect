using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Domain.Entities.Contacts;
using AthleteConnect.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Repository.Contacts
{
    public class ContactMessageRepository : BaseRepository<ContactMessage>, IContactMessageRepository
    {
        public ContactMessageRepository(AppDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService)
        {
        }


        public async Task AddAsync(ContactMessage message)
        {
            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();
        }

        public async Task<ContactMessage> GetByIdAsync(int id)
        {
            return await _context.ContactMessages.FindAsync(id);
        }

        public async Task<IEnumerable<ContactMessage>> GetAllAsync()
        {
            return await _context.ContactMessages.ToListAsync();
        }
        public async Task UpdateAsync(ContactMessage message)
        {
            _context.ContactMessages.Update(message);
            await _context.SaveChangesAsync();
        }
    }
}
