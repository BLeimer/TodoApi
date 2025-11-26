using Microsoft.EntityFrameworkCore;
using Todo.Core.Entities.Categories;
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
        public DbSet<Category> Category { get; set; }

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

            modelBuilder.Entity<TodoItem>()
                .Property(t => t.CategoryId)
                    .HasColumnName("IdCategoria");

            modelBuilder.Entity<TodoItem>()
                    .HasOne(t => t.Category)
                    .WithMany(t => t.TodoItems)
                    .HasForeignKey(t => t.CategoryId)
                    .IsRequired(false);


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


            //Category
            modelBuilder.Entity<Category>()
               .ToTable("Categorias")
               .HasKey(c => c.Id);

            modelBuilder.Entity<Category>()
               .Property(c => c.Id)
                   .HasColumnName("Id");

            modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                    .HasColumnName("Nombre");

        }
    }
}
