namespace GitHub
{
    internal class Commit
    {
        public Commit(string name, List<File> files, Account account, string description, int id) 
        {
            Name = name;
            Files = files; 
            Account = account;
            Description = description;
            Id = id;
        }
        
        public string Name { get; set; }

        public List<File> Files { get; set; } = new List<File>();

        public Account Account { get; set; }

        public string Description { get; set; }

        public int Id { get; set; }
    }
}
