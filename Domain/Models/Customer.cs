namespace Domain.Models
{
    public class Customer
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public int Age { get; set; }
        public string Address { get; set; } = null!;


        public ICollection<Account> Accounts { get; set; } = new List<Account>();

        public void UpdateName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name) && !name.Contains("_"))
            {
                Name = name;
            }
        }
    }
}
