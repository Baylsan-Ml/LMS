using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem

{
    public abstract class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public Book[] BorrowedBooks { get; set; }
        public int BorrowIndex = 0;
        public Member() { }
        public Member(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
            BorrowedBooks = new Book[GetMaxBorrowLimit()];
        }
        public abstract int GetMaxBorrowLimit();
        public bool BorrowBook(Book book)
        {
            if (BorrowIndex >= GetMaxBorrowLimit())
            {
                Console.WriteLine("Borrow limit reached");
                return false;
            }

            BorrowedBooks[BorrowIndex++] = book;
            book.IsBorrowed = true;

            return true;
        }
        public bool ReturnBook(Book book)
        {
            for (int i = 0; i < BorrowIndex; i++)
            {
                if (BorrowedBooks[i] == book)
                {
                    BorrowedBooks[i] = null;
                    book.IsBorrowed = false;
                    BorrowIndex--;
                    return true;
                }
            }

            return false;
        }

        // operator >
        public static bool operator >(Member m1, Member m2)
        {
            return m1.BorrowIndex > m2.BorrowIndex;
        }
        // operator <
        public static bool operator <(Member m1, Member m2)
        {
            return m1.BorrowIndex < m2.BorrowIndex;
        }
        // operator +
        public static int operator +(Member m1, Member m2)
        {
            return m1.BorrowIndex + m2.BorrowIndex;
        }

    }
}
