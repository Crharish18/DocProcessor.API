using Microsoft.EntityFrameworkCore;
using DocProcessor.API.Models.Domain;

public class DocProcessorDbContext : DbContext
{
    public DocProcessorDbContext(DbContextOptions<DocProcessorDbContext> options) : base(options) { 
    }
    public DbSet<Document> Documents { get; set; }
}
