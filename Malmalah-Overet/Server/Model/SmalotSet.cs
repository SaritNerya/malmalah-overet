namespace Model
{
    /// <summary>
    /// Represents a dress set (e.g. a gown that comes with a jacket or accessories).
    /// Tracks how many pieces are included in the set.
    /// </summary>
    public class SmalotSet : BaseEntity
    {
        public int PieceCount { get; set; }  // MisSet – number of items in the set
    }
}
