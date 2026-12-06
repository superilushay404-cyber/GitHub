namespace GitHub
{
    internal class Branch
    {
        public Branch(string name, List<Commit> commit)
        {
            Name = name;
            Log = commit;
        }

        public Branch(string name)
        {
            Name = name;
        }
        public string Name { get; set; }
        public List<Commit> Log { get; set; } = new List<Commit>();
    }
}
