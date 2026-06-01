namespace Model
{
    /// <summary>
    /// Abstract base class that provides an auto-incremented Id property
    /// to all domain entities in the system.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
    }
}
