using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalamTech.Core.Entities;

namespace SalamTech.Core.Infrastructure.Configurations
{
    public class PatientRelationshipTypeConfiguration : IEntityTypeConfiguration<PatientRelationshipType>
    {
        public void Configure(EntityTypeBuilder<PatientRelationshipType> builder)
        {
            builder.ToTable("PatientRelationshipType");
            builder.HasKey(x => x.Id);
            
            // Ignore the base class properties that don't exist in the database
            builder.Ignore(x => x.Inactive);
            builder.Ignore(x => x.IsDeleted);
            
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(x => x.NameAr)
                .IsRequired()
                .HasMaxLength(100);
                
            // Seed some common relationship types
           
        }
    }
}
