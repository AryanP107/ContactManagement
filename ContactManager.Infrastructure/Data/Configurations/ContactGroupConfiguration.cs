

using ContactManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContactManager.Infrastructure.Data.Configurations
{
    public class ContactGroupConfiguration : IEntityTypeConfiguration<ContactGroup>
    {
        public void Configure(EntityTypeBuilder<ContactGroup> builder)
        {
            builder.ToTable("ContactGroups");
            builder.HasKey(x => new
            {
                x.ContactId,
                x.GroupId
            });

            builder.HasOne(x => x.Contact)
               .WithMany(x => x.ContactGroups)
               .HasForeignKey(x => x.ContactId);

            builder.HasOne(x => x.Group)
               .WithMany(x => x.ContactGroups)
               .HasForeignKey(x => x.GroupId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
