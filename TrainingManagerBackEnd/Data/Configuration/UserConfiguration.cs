using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingManagerBackEnd.Models;

namespace TrainingManager.Data.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            //rinomino tabella
            builder.ToTable("Users");
            builder.Property(u => u.RegistrationDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}