namespace Model
{
    /// <summary>
    /// Represents a dress listing available for rent.
    /// Each dress belongs to a Mascir (lessor) and tracks its rental history.
    /// </summary>
    public class Smalot : BaseEntity
    {
        public int       Price        { get; set; }
        public Mascir    Mascir       { get; set; }
        public bool      IsSet        { get; set; }  // Whether the dress comes as a set
        public Zeva      Color        { get; set; }  // Zeva1
        public string    Size         { get; set; }  // Mida – letters (S/M/L) or numeric
        public int       TimesRented  { get; set; }  // MisShimoosh – lessor must update after each use
        public string    Notes        { get; set; }  // Earot – lessor notes about the dress
        public string    ImagePath    { get; set; }  // Pic – stored file path
        public int       DressRating  { get; set; }  // DeroogSim – crowd-sourced 1–5 rating
        public SmalotSet SetDetails   { get; set; }  // MisSet – set info if IsSet == true
    }
}
