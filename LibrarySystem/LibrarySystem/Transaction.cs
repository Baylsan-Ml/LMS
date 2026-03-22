namespace LibrarySystem
{
    public enum TransactionType
    {
        Borrow,
        Return
    }

    public class Transaction
    {
        public int Id;
        public string BookTitle;
        public string MemberName;
        public DateTime Date;
        public TransactionType Type;

        public Transaction(int id, string bookTitle, string memberName, TransactionType type)
        {
            Id = id;
            BookTitle = bookTitle;
            MemberName = memberName;
            Date = DateTime.Now;
            Type = type;
        }
        public Transaction(int id, string bookTitle, string memberName, DateTime date, TransactionType type)
        {
            Id = id;
            BookTitle = bookTitle;
            MemberName = memberName;
            Date = date;
            Type = type;
        }
        public void Display()
        {
            Console.WriteLine($"[{Id}] {Type} - {BookTitle} by {MemberName} on {Date}");
            Console.WriteLine("---------------------------------------------");
        }
    }
}