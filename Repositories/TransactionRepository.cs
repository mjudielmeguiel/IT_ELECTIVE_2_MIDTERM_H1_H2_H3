using IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Models;

namespace IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Repositories
{
    public static class TransactionRepository
    {
        public static List<Transaction> Transactions { get; set; } = new();
        private static int _nextId = 1;
        public static int GetNextTransactionId() => _nextId++;
    }
}