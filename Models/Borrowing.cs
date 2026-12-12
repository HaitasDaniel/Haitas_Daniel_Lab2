using System.ComponentModel.DataAnnotations;

namespace Haitas_Daniel_Lab2.Models
{
    public class Borrowing
    {
        public int ID { get; set; }

        public int? MemberID { get; set; }      // cine a împrumutat
        public Member? Member { get; set; }

        public int? BookID { get; set; }        // ce carte
        public Book? Book { get; set; }

        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; } // până când o returnează
    }
}