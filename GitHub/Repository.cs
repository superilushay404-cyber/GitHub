namespace GitHub
{
    internal class Repository
    {
        public Repository(string name)
        {
            Name = name;
        }

        public string Name { get; set; }

        public List<File> Files { get; set; } = new List<File>();

        public List<Branch> Branches { get; set; } = new List<Branch>();
    }
}
