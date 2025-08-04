using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class AccountDAO
    {
        private readonly FuhrmContext _context;
        public AccountDAO(FuhrmContext context)
        {
            _context = context;
        }
        public AccountDAO()
        {
            _context = new FuhrmContext();
        }
        public List<Account> GetAllAccounts()
        {
            try
            {
                using (var context = new FuhrmContext())
                {
                    var accounts = context.Accounts
                        .Include(a => a.Role)
                        .ToList();

                    return accounts;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching accounts: {ex.Message}");
                return new List<Account>();
            }
        }

        public List<Role> GetRoles()
        {
            try
            {
                using (var context = new FuhrmContext())
                {
                    var roles = context.Roles
                        .ToList();

                    return roles;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching accounts: {ex.Message}");
                return new List<Role>();
            }
        }

        public Account GetAccountById(int accountId)
        {
            return _context.Accounts.Include(a => a.Role).FirstOrDefault(a => a.AccountId == accountId);
        }

        public Account GetAccountByUsername(string username)
        {
            return _context.Accounts.Include(a => a.Role).FirstOrDefault(a => a.Username.Equals(username));
        }
        public Employee GetEmployeeByUsername(int accountId)
        {
            return _context.Employees
                 .Include(e => e.Account)
                 .FirstOrDefault(e => e.AccountId == accountId);
        }
        public void AddAccount(Account account)
        {
            _context.Accounts.Add(account);
            _context.SaveChanges();
        }

        public void UpdateAccount(Account account)
        {
            try
            {
                using var db = new FuhrmContext();
                db.Entry<Account>(account).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating account: {ex.Message}");
            }
        }

        public void DeleteAccount(int accountId)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // Lấy tài khoản cùng với các nhân viên liên quan
                    var account = _context.Accounts
                        .Include(a => a.Employees) // Load danh sách nhân viên
                        .FirstOrDefault(a => a.AccountId == accountId);

                    if (account == null)
                    {
                        throw new Exception("Account not found.");
                    }

                    // Xóa dữ liệu lương trước nếu có
                    foreach (var employee in account.Employees)
                    {
                        var salary = _context.Salaries.FirstOrDefault(s => s.EmployeeId == employee.EmployeeId);
                        if (salary != null)
                        {
                            _context.Salaries.Remove(salary);
                        }
                    }

                    // Xóa tất cả Employees trước khi xóa Account
                    if (account.Employees.Any())
                    {
                        _context.Employees.RemoveRange(account.Employees);
                    }

                    // Xóa Account
                    _context.Accounts.Remove(account);
                    _context.SaveChanges();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception($"Failed to delete account: {ex.Message}", ex);
                }
            }
        }


        public Account GetAccountByEmployeeId(int employeeId)
        {
            return _context.Accounts
                .FirstOrDefault(a => a.Employees.Any(e => e.EmployeeId == employeeId));
        }
    }
}
