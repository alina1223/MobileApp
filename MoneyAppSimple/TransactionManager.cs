using Microsoft.Maui.Graphics;
using System.Collections.ObjectModel;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace MoneyAppSimple
{
    public static class TransactionManager
    {
        private const string TransactionsKey = "SavedTransactions";
        private const string UserNameKey = "UserName";
        private const string BalanceKey = "CurrentBalance";
        private const string IncomeKey = "TotalIncome";
        private const string ExpensesKey = "TotalExpenses";
        private const string GoalsKey = "SavedGoals";

        public static ObservableCollection<Transaction> Transactions { get; set; }
            = new ObservableCollection<Transaction>();

        public static ObservableCollection<Goal> Goals { get; set; }
            = new ObservableCollection<Goal>();

        public static decimal CurrentBalance { get; set; }
        public static decimal TotalIncome { get; set; }
        public static decimal TotalExpenses { get; set; }

        public static string UserName { get; set; } = "Utilizator";

        static TransactionManager()
        {
            LoadData();

            if (Transactions.Count == 0)
            {
                LoadDemoData();
                SaveData();
            }

            if (Goals.Count == 0)
            {
                LoadDemoGoals();
                SaveGoals();
            }
        }

        // ADAUGĂ ACEASTĂ METODĂ PENTRU A DECLANȘA EVENIMENTUL
        public static void NotifyDataChanged()
        {
            OnDataChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void UpdateUserName(string newName)
        {
            UserName = newName;
            SaveData();
            OnDataChanged?.Invoke(null, EventArgs.Empty); // IMPORTANT!
        }

        public static void AutoSave()
        {
            SaveData();
            SaveGoals();
        }

        public static void SaveAllSettings()
        {
            SaveData();
            SaveGoals();
        }

        public static void ReloadDemoData()
        {
            ResetAllData();
            LoadDemoData();
            LoadDemoGoals();
            SaveData();
            SaveGoals();
            NotifyDataChanged();
        }

        public static void ResetAllData()
        {
            try
            {
                Console.WriteLine("🔨 Reseting all data...");

                // 1. Golește toate listele
                Transactions.Clear();
                Goals.Clear();

                // 2. Resetează toate variabilele
                CurrentBalance = 0;
                TotalIncome = 0;
                TotalExpenses = 0;
                UserName = "Utilizator";

                // 3. Șterge toate preferințele din storage
                Preferences.Remove(TransactionsKey);
                Preferences.Remove(GoalsKey);
                Preferences.Remove(BalanceKey);
                Preferences.Remove(IncomeKey);
                Preferences.Remove(ExpensesKey);
                Preferences.Remove(UserNameKey);

                Console.WriteLine("✅ All data reset complete!");

                // 4. Notifică toți ascultătorii
                NotifyDataChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error resetting data: {ex.Message}");
            }
        }

        public static void ClearAllPreferences()
        {
            try
            {
                // Șterge TOATE preferințele aplicației
                Preferences.Clear();
                Console.WriteLine("✅ All preferences cleared!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error clearing preferences: {ex.Message}");
            }
        }

        private static void LoadDemoData()
        {
            AddTransaction(new Transaction
            {
                Description = "Salariu Decembrie",
                Amount = 8500m,
                Category = "Salariu",
                Date = DateTime.Now.AddDays(-2),
                Type = TransactionType.Income,
                Icon = "💰",
                Color = Color.FromArgb("#10B981")
            }, false);

            AddTransaction(new Transaction
            {
                Description = "Cumpărături Lidl",
                Amount = 325.75m,
                Category = "Mâncare",
                Date = DateTime.Now.AddDays(-1),
                Type = TransactionType.Expense,
                Icon = "🛒",
                Color = Color.FromArgb("#EF4444")
            }, false);

            AddTransaction(new Transaction
            {
                Description = "Netflix Subscription",
                Amount = 45m,
                Category = "Divertisment",
                Date = DateTime.Now.AddHours(-12),
                Type = TransactionType.Expense,
                Icon = "🎬",
                Color = Color.FromArgb("#EF4444")
            }, false);

            AddTransaction(new Transaction
            {
                Description = "Freelance Project",
                Amount = 2500m,
                Category = "Freelance",
                Date = DateTime.Now.AddHours(-6),
                Type = TransactionType.Income,
                Icon = "💼",
                Color = Color.FromArgb("#10B981")
            }, false);

            AddTransaction(new Transaction
            {
                Description = "Restaurant",
                Amount = 180m,
                Category = "Mâncare",
                Date = DateTime.Now.AddHours(-3),
                Type = TransactionType.Expense,
                Icon = "🍽️",
                Color = Color.FromArgb("#EF4444")
            }, false);

            CalculateTotals();
        }

        private static void LoadDemoGoals()
        {
            Goals.Add(new Goal
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Fond de urgență",
                Description = "Economii pentru situații neprevăzute",
                TargetAmount = 10000m,
                CurrentAmount = 4200m,
                Deadline = DateTime.Now.AddMonths(6),
                Icon = "💰",
                Color = Color.FromArgb("#10B981"),
                CreatedDate = DateTime.Now.AddMonths(-1),
                IsCompleted = false
            });

            Goals.Add(new Goal
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Vacanță la mare",
                Description = "Vacanță de vară la Black Sea",
                TargetAmount = 5000m,
                CurrentAmount = 1500m,
                Deadline = DateTime.Now.AddMonths(3),
                Icon = "🏖️",
                Color = Color.FromArgb("#3B82F6"),
                CreatedDate = DateTime.Now.AddMonths(-2),
                IsCompleted = false
            });

            Goals.Add(new Goal
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Laptop nou",
                Description = "Laptop pentru muncă și studii",
                TargetAmount = 8000m,
                CurrentAmount = 3000m,
                Deadline = DateTime.Now.AddMonths(4),
                Icon = "💻",
                Color = Color.FromArgb("#8B5CF6"),
                CreatedDate = DateTime.Now.AddMonths(-1),
                IsCompleted = false
            });

            Goals.Add(new Goal
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Telefon nou",
                Description = "Smartphone flagship",
                TargetAmount = 4000m,
                CurrentAmount = 4000m,
                Deadline = DateTime.Now.AddMonths(-1),
                Icon = "📱",
                Color = Color.FromArgb("#6B7280"),
                CreatedDate = DateTime.Now.AddMonths(-3),
                IsCompleted = true,
                CompletedDate = DateTime.Now.AddDays(-15)
            });
        }

        public static void LoadData()
        {
            try
            {
                UserName = Preferences.Get(UserNameKey, "Utilizator");

                CurrentBalance = decimal.Parse(Preferences.Get(BalanceKey, "0"));
                TotalIncome = decimal.Parse(Preferences.Get(IncomeKey, "0"));
                TotalExpenses = decimal.Parse(Preferences.Get(ExpensesKey, "0"));

                var transactionsJson = Preferences.Get(TransactionsKey, string.Empty);
                if (!string.IsNullOrEmpty(transactionsJson))
                {
                    var transactions = JsonSerializer.Deserialize<List<Transaction>>(transactionsJson);
                    if (transactions != null)
                    {
                        Transactions.Clear();
                        foreach (var transaction in transactions.OrderByDescending(t => t.Date))
                        {
                            Transactions.Add(transaction);
                        }
                    }
                }

                var goalsJson = Preferences.Get(GoalsKey, string.Empty);
                if (!string.IsNullOrEmpty(goalsJson))
                {
                    var goals = JsonSerializer.Deserialize<List<Goal>>(goalsJson);
                    if (goals != null)
                    {
                        Goals.Clear();
                        foreach (var goal in goals.OrderByDescending(g => g.CreatedDate))
                        {
                            Goals.Add(goal);
                        }
                    }
                }
            }
            catch
            {
                LoadDemoData();
                LoadDemoGoals();
            }
        }

        public static void SaveData()
        {
            try
            {
                Preferences.Set(UserNameKey, UserName);

                Preferences.Set(BalanceKey, CurrentBalance.ToString());
                Preferences.Set(IncomeKey, TotalIncome.ToString());
                Preferences.Set(ExpensesKey, TotalExpenses.ToString());

                var transactionsJson = JsonSerializer.Serialize(Transactions.ToList());
                Preferences.Set(TransactionsKey, transactionsJson);
            }
            catch
            {
                // Ignoră erorile
            }
        }

        public static void SaveGoals()
        {
            try
            {
                var goalsJson = JsonSerializer.Serialize(Goals.ToList());
                Preferences.Set(GoalsKey, goalsJson);
            }
            catch
            {
                // Ignoră erorile
            }
        }

        public static void AddTransaction(Transaction transaction, bool save = true)
        {
            Transactions.Insert(0, transaction);

            if (transaction.Type == TransactionType.Income)
            {
                CurrentBalance += transaction.Amount;
                TotalIncome += transaction.Amount;
            }
            else
            {
                CurrentBalance -= transaction.Amount;
                TotalExpenses += transaction.Amount;
            }

            if (save)
            {
                SaveData();
            }

            NotifyDataChanged();
        }

        public static void DeleteTransaction(string transactionId)
        {
            var transaction = Transactions.FirstOrDefault(t => t.Id == transactionId);
            if (transaction != null)
            {
                Transactions.Remove(transaction);

                if (transaction.Type == TransactionType.Income)
                {
                    CurrentBalance -= transaction.Amount;
                    TotalIncome -= transaction.Amount;
                }
                else
                {
                    CurrentBalance += transaction.Amount;
                    TotalExpenses -= transaction.Amount;
                }

                SaveData();
                NotifyDataChanged();
            }
        }

        public static void AddGoal(Goal goal)
        {
            Goals.Add(goal);
            SaveGoals();
            NotifyDataChanged();
        }

        public static void UpdateGoal(Goal updatedGoal)
        {
            var goal = Goals.FirstOrDefault(g => g.Id == updatedGoal.Id);
            if (goal != null)
            {
                goal.Title = updatedGoal.Title;
                goal.Description = updatedGoal.Description;
                goal.TargetAmount = updatedGoal.TargetAmount;
                goal.CurrentAmount = updatedGoal.CurrentAmount;
                goal.Deadline = updatedGoal.Deadline;
                goal.Icon = updatedGoal.Icon;
                goal.Color = updatedGoal.Color;
                goal.IsCompleted = updatedGoal.IsCompleted;

                if (goal.IsCompleted && goal.CompletedDate == DateTime.MinValue)
                {
                    goal.CompletedDate = DateTime.Now;
                }

                SaveGoals();
                NotifyDataChanged();
            }
        }

        public static void DeleteGoal(string goalId)
        {
            var goal = Goals.FirstOrDefault(g => g.Id == goalId);
            if (goal != null)
            {
                Goals.Remove(goal);
                SaveGoals();
                NotifyDataChanged();
            }
        }

        private static void CalculateTotals()
        {
            TotalIncome = Transactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            TotalExpenses = Transactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            CurrentBalance = TotalIncome - TotalExpenses;
        }

        public static Dictionary<string, decimal> GetCategorySummary(bool forIncome = false)
        {
            return Transactions
                .Where(t => forIncome ? t.Type == TransactionType.Income : t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        }

        public static List<Transaction> GetRecentTransactions(int count = 10)
        {
            return Transactions
                .OrderByDescending(t => t.Date)
                .Take(count)
                .ToList();
        }

        public static List<Goal> GetActiveGoals()
        {
            return Goals
                .Where(g => !g.IsCompleted)
                .OrderBy(g => g.Deadline)
                .ToList();
        }

        public static List<Goal> GetCompletedGoals()
        {
            return Goals
                .Where(g => g.IsCompleted)
                .OrderByDescending(g => g.CompletedDate)
                .ToList();
        }

        public static event EventHandler OnDataChanged;
    }
}