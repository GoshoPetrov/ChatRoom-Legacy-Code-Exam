using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Data
{
    public class ApplicationDbContext : IdentityDbContext<ChatUser>
    {
        private readonly bool seedDb;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, bool seedDb = true)
            : base(options)
        {
            this.seedDb = seedDb;
        }

        public DbSet<ChatRoom> ChatRooms { get; set; } = null!;

        public DbSet<Message> Messages { get; set; } = null!;

        public DbSet<ChatRoomUser> ChatRoomsUsers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<ChatRoomUser>()
                .HasKey(cu => new { cu.ChatRoomId, cu.ChatUserId });

            builder
                .Entity<ChatRoom>()
                .HasOne(r => r.Owner)
                .WithMany(u => u.IsOwnerOf)
                .HasForeignKey(t => t.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Message>()
                .HasOne(t => t.ChatRoom)
                .WithMany(b => b.Messages)
                .HasForeignKey(t => t.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .Entity<Message>()
                .HasOne(t => t.Owner)
                .WithMany(u => u.Messages)
                .HasForeignKey(t => t.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            if (this.seedDb)
            {
                ChatRoomSeed.SeedDatabase(builder);
            }

            base.OnModelCreating(builder);
        }
    }
}
