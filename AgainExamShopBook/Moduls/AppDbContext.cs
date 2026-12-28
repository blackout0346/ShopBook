using HomeSeller.CartService.Module;
using Microsoft.EntityFrameworkCore;

namespace AgainExamShopBook.Moduls;

public class AppDbContext : DbContext
{
    public DbSet<Books> Books { get; set; }
    public DbSet<Author> Author { get; set; }
    public DbSet<ImagesItem> ImagesItem { get; set; }
    public DbSet<Publishers>  Publishers { get; set; }
    public DbSet<Cart>  Cart { get; set; }
    public DbSet<CartItem>   CartItem { get; set; }
    public DbSet<Users> Users { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("ShopBooks");
        modelBuilder.Entity<Books>(entity =>
        {
            entity.HasOne(e => e.Author).WithMany(e => e.Books).HasForeignKey(a => a.AuthorId);
            entity.HasOne(e => e.Publisher).WithMany(e => e.Books).HasForeignKey(a => a.PublisherId);
            entity.HasMany(e=>e.Images).WithOne(e => e.Book).HasForeignKey(a => a.BookId);
            
        });
        modelBuilder.Entity<Users>(entity =>
        {
            entity.HasMany(e => e.Cart).WithOne(e => e.User).HasForeignKey(a => a.UserId);
        });
    }
    
}