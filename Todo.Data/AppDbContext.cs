using Microsoft.EntityFrameworkCore;
using Todo.Core.Entities.TodoItems;
using Todo.Core.Entities.Users;

namespace Todo.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
            
        }
        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<User> User { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Todo Items
            modelBuilder.Entity<TodoItem>()
                .ToTable("Items")
                .HasKey(t => t.Id);

            modelBuilder.Entity<TodoItem>()
                .Property(t => t.Id)
                    .HasColumnName("Id");

            modelBuilder.Entity<TodoItem>()
                .Property(t => t.Description)
                    .HasColumnName("Descripcion");

            modelBuilder.Entity<TodoItem>()
                .Property(t => t.Date)
                    .HasColumnName("Fecha");

            modelBuilder.Entity<TodoItem>()
                .Property(t => t.Status)
                    .HasColumnName("Status");


            //User
            modelBuilder.Entity<User>()
               .ToTable("Usuarios")
               .HasKey(u => u.Id);

            modelBuilder.Entity<User>()
                .Property(u => u.Id)
                    .HasColumnName("Id");

            modelBuilder.Entity<User>()
                .Property(u => u.Name)
                    .HasColumnName("Nombre");

            modelBuilder.Entity<User>()
                .Property(u => u.Password)
                    .HasColumnName("Password");

            modelBuilder.Entity<User>()
                .HasMany(u => u.TodoItem)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
