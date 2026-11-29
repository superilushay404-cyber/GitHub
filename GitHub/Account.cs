namespace GitHub
{
    internal class Account
    {
        public Account(string name)
        {
            Name = name;
        }
        public string Name { get; set; }

        public bool IsActive { get; set; }
    }
}
