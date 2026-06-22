namespace FranchisorDesktop.Models
{
    public class Lookup
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public override string ToString() => Name;
    }
}
