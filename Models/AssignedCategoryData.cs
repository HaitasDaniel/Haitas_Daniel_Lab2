namespace Haitas_Daniel_Lab2.Models
{
    public class AssignedCategoryData
    {
        public int CategoryID { get; set; }   // ce categorie e (numărul ei)
        public string Name { get; set; }      // numele afișat lângă checkbox
        public bool Assigned { get; set; }    // true = bifat, false = nebifat
    }
}