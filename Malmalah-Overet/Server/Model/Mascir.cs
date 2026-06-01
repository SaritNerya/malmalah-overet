namespace Model
{
    /// <summary>
    /// Represents a dress lessor — a person who lists their dress(es) for rent.
    /// Stores contact information and a city reference.
    /// </summary>
    public class Mascir : BaseEntity
    {
        public string Name      { get; set; }
        public string Telephone { get; set; }
        public string Mail      { get; set; }
        public string Notes     { get; set; }  // Earot – e.g. "don't call between 14:00–16:00"
        public int    Rating    { get; set; }  // Deroog 1–5, updated after each rental
        public Cities City      { get; set; }
    }
}
