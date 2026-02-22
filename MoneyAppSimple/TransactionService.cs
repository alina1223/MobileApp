using Microsoft.Maui.Graphics;
using System.Collections.ObjectModel;

namespace MoneyAppSimple
{
	public static class TransactionService
	{
		public static ObservableCollection<Transaction> Transactions { get; set; }
			= new ObservableCollection<Transaction>();

		public static decimal CurrentBalance { get; private set; } = 8425.50m;
		public static decimal TotalIncome { get; private set; } = 12500.00m;
		public static decimal TotalExpenses { get; private set; } = 4074.50m;

		static TransactionService()
		{
			LoadDemoData();
		}

		private static void LoadDemoData()
		{
			// Date demo
			AddTransaction(new Transaction
			{
				Description = "Salariu Decembrie",
				Amount = 8500m,
				Category = "Salariu",
				Date = DateTime.Now.AddDays(-2),
				Type = TransactionType.Income,
				Icon = "💰",
				Color = Color.FromArgb("#10B981")
			});

			AddTransaction(new Transaction
			{
				Description = "Cumpărături Lidl",
				Amount = 325.75m,
				Category = "Mâncare",
				Date = DateTime.Now.AddDays(-1),
				Type = TransactionType.Expense,
				Icon = "🛒",
				Color = Color.FromArgb("#EF4444")
			});

			AddTransaction(new Transaction
			{
				Description = "Netflix Subscription",
				Amount = 45m,
				Category = "Divertisment",
				Date = DateTime.Now.AddHours(-12),
				Type = TransactionType.Expense,
				Icon = "🎬",
				Color = Color.FromArgb("#EF4444")
			});

			AddTransaction(new Transaction
			{
				Description = "Freelance Project",
				Amount = 2500m,
				Category = "Freelance",
				Date = DateTime.Now.AddHours(-6),
				Type = TransactionType.Income,
				Icon = "💼",
				Color = Color.FromArgb("#10B981")
			});

			AddTransaction(new Transaction
			{
				Description = "Restaurant",
				Amount = 180m,
				Category = "Mâncare",
				Date = DateTime.Now.AddHours(-3),
				Type = TransactionType.Expense,
				Icon = "🍽️",
				Color = Color.FromArgb("#EF4444")
			});
		}

		public static void AddTransaction(Transaction transaction)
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

			OnDataChanged?.Invoke(null, EventArgs.Empty);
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

				OnDataChanged?.Invoke(null, EventArgs.Empty);
			}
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

		public static event EventHandler OnDataChanged;
	}
}