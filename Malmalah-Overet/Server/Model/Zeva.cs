namespace Model
{
    /// <summary>
    /// Represents a dress color option.
    /// Populated from the Colors lookup table in the database.
    /// </summary>
    public class Zeva : BaseEntity
    {
        public string ColorName { get; set; }
    }
}
