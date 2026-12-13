namespace GymManagementSystemG02.Entities
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }   // migration in Part 05 shows this column as nullable
    }
}
