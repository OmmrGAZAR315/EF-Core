using GymManagement.Entities.Enums;

namespace GymManagement.Entities
{
    public abstract class GymUser:BaseEntity
    {
        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; } = null!;
    }
}
