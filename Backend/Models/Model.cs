using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Backend.Models
{
    internal class MyContext : DbContext
    {
        public DbSet<Document> Documents { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<DocumentUser> DocumentUsers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentUser>()
                .Property(du => du.Role)
                .HasConversion<string>();
        }
        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
            
        }

    }
    public class Document
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public byte[] YjsDocument { get; set; } = [];
        public string? Title { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        public virtual ICollection<DocumentUser> DocumentUsers { get; set; } = new List<DocumentUser>();

    }
    public class User
    {
        public string UserName { get; set; } = string.Empty;
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Created = DateTime.UtcNow;
        //maybe add a last visted field later

        public virtual ICollection<DocumentUser> DocumentUsers { get; set; } = new List<DocumentUser>();
    }
    public enum DocumentRoles
    {
        Owner,
        Editor,
        Viewer
    }
    public class DocumentUser
    {
        public Guid DocumentId { get; set; }
        public Guid UserId { get; set; }
        public Document Document { get; set; } = null!;
        public User User { get; set; } = null!;
        public DocumentRoles Role { get; set; }
        public DateTime LastUpdatedByUser { get; set; } = DateTime.UtcNow; 
    }

    
}