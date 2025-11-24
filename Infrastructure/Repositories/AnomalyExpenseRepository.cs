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
    public class AnomalyExpenseRepository : IAnomalyExpenseRepository
    {
        private readonly ProcurementDbContext _context;

        public AnomalyExpenseRepository(ProcurementDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AnomalyExpense anomalyExpense)
        {
            await _context.AnomalyExpenses.AddAsync(anomalyExpense);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var anomalyExpenses = await _context.AnomalyExpenses.FindAsync(id);
            if (anomalyExpenses != null)
            {
                _context.AnomalyExpenses.Remove(anomalyExpenses);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ICollection<AnomalyExpense>> GetAllAsync()
        {
            return await _context.AnomalyExpenses.Include(expense => expense.Purchase).ToListAsync();
        }

        public async Task<AnomalyExpense?> GetByIdAsync(Guid id)
        {
            return await _context.AnomalyExpenses.Include(expense => expense.Purchase)
                .FirstOrDefaultAsync(expense => expense.Id == id);
        }

        public async Task UpdateAsync(AnomalyExpense anomalyExpense)
        {
            _context.AnomalyExpenses.Update(anomalyExpense);
            await _context.SaveChangesAsync();
        }
    }
}
