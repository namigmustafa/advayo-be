using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.Seeds;

public class ReviewItemTypeSeed : IEntityTypeConfiguration<ReviewItemType>
{
    public void Configure(EntityTypeBuilder<ReviewItemType> builder)
    {
        builder.HasData(
        new ReviewItemType { Id = 1, Text = "TextBox" },
        new ReviewItemType { Id = 2, Text = "Editor" },
        new ReviewItemType { Id = 3, Text = "Checkbox" },
        new ReviewItemType { Id = 4, Text = "RadioButton" },
        new ReviewItemType { Id = 5, Text = "Dropdownlist" },
        new ReviewItemType { Id = 6, Text = "Start" },
        new ReviewItemType { Id = 7, Text = "Smile" },
        new ReviewItemType { Id = 8, Text = "NumericUpDown" });
    }
}
