namespace GitHub
{
    internal class File
    {
        public File (string name, string text, int id) 
        {
            Name = name;
            Text = text;
            Id = id;
        }
        
        public string Name { get; set; }

        public string Text { get; set; }

        public int Id { get; set; }
    }
}
