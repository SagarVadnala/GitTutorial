using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


// Fluent Configuration in EF
namespace TodoProject.Domain.Configurations
{
    public class TodoTableConfiguration : IEntityTypeConfiguration<Todos>
    {
        public void Configure(EntityTypeBuilder<Todos> builder)
        {
            builder.HasKey(x => x.TodoId);  // primary key

            builder.Property(x => x.TodoName).IsRequired().HasMaxLength(50);

            builder.Property(x => x.IsCompleted).IsRequired().HasDefaultValue(false);

            builder.Property(x => x.CreatedDate).IsRequired().HasDefaultValue("02-02-2025");
        }
    }
}
/*
 * 
 *  create table Todo(
 *  TodoId         int primary key,
 *  ToDoName       nvarchar(50) not null,
 *  IsComplete     bit default false,
 *  CreatedDate    datetime)
 *  
 * 
 * 
 */