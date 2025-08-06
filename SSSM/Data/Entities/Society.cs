using System.Security.Cryptography.X509Certificates;

namespace SSSM.Data.Entities
{
    public class Society
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Pin { get; set; }
        public int NumberOfHouse { get; set; }
        public string Filename {  get; set; }

    }
}
