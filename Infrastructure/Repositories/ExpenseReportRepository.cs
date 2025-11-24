using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ExpenseReportRepository : IExpenseReportRepository
    {
        private readonly ProcurementDbContext _context;

        public ExpenseReportRepository(ProcurementDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ExpenseReport report)
        {
            await _context.ExpenseReports.AddAsync(report);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var report = await _context.ExpenseReports.FindAsync(id);
            if (report != null)
            {
                _context.ExpenseReports.Remove(report);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ICollection<ExpenseReport>> GetAllAsync()
        {
            return await _context.ExpenseReports.Include(report => report.User).Include(report => report.Budget).ToListAsync();
        }

        public async Task<ExpenseReport?> GetByIdAsync(Guid id)
        {
            return await _context.ExpenseReports.Include(report => report.User).Include(report => report.Budget)
                .FirstOrDefaultAsync(purchase => purchase.Id == id);
        }

        public async Task UpdateAsync(ExpenseReport report)
        {
            _context.ExpenseReports.Update(report);
            await _context.SaveChangesAsync();
        }
    }
}
