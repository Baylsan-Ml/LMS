namespace LibrarySystem
{
    public class Library : IFineCalculator
    {
        public Book[] Books;
        public Member[] Members;
        public Transaction[] Transactions;

        int bookIndex = 0;
        int memberIndex = 0;
        int transactionIndex = 0;

        public static int TotalBorrowedBooks = 0;

        public Library(int bookSize, int memberSize, int transSize)
        {
            Books = new Book[bookSize];
            Members = new Member[memberSize];
            Transactions = new Transaction[transSize];
        }

        public void AddBook(Book book)
        {
            Books[bookIndex++] = book;
        }

        public void AddMember(Member member)
        {
            Members[memberIndex++] = member;
        }

        Member FindMember(int id)
        {
            for (int i = 0; i < memberIndex; i++)
                if (Members[i].Id == id)
                    return Members[i];

            return null;
        }

        Book FindBook(int id)
        {
            for (int i = 0; i < bookIndex; i++)
                if (Books[i].Id == id)
                    return Books[i];

            return null;
        }

        public void BorrowBook(int memberId, int bookId)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m == null || b == null)
                return;

            if (b.IsBorrowed)
            {
                Console.WriteLine("Book already borrowed");
                return;
            }

            if (m.BorrowBook(b))
            {
                TotalBorrowedBooks++;

                Transactions[transactionIndex++] = new Transaction(
                    transactionIndex,
                    b.Title,
                    m.Name,
                    DateTime.Now,
                    TransactionType.Borrow
                    );
            }
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m == null || b == null)
                return;

            if (m.ReturnBook(b))
            {
                TotalBorrowedBooks--;

                double fine = CalculateFine(daysLate);

                if (fine > 0)
                    Console.WriteLine($"Late fine for {m.Name} = {fine}");
            }

            Transactions[transactionIndex++] = new Transaction(
                transactionIndex,
                b.Title,
                m.Name,
                DateTime.Now,
                TransactionType.Return
                );
        }

        public void PrintTransactions()
        {
            for (int i = 0; i < transactionIndex; i++)
            {
                var t = Transactions[i];
                Console.WriteLine($"{t.Type} - {t.BookTitle} - {t.MemberName} - {t.Date}");
            }
        }

        public double CalculateFine(int daysLate)
        {
            return daysLate * 2;
        }
    }
}