using ApiTemplate.Core.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiTemplate.Context.Mappings;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(nameof(User), schema: "Auth")
            .HasKey(x => x.Id);

        builder.HasIndex(x => x.Email).IsUnique(true);
    }
}
