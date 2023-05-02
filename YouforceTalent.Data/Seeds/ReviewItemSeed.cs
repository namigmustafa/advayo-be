using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.Seeds;

public class ReviewItemSeed : IEntityTypeConfiguration<ReviewItem>
{
    public void Configure(EntityTypeBuilder<ReviewItem> builder)
    {
        builder.HasData(
                new ReviewItem
                {
                    Id = 1,
                    Title = "Can you evaluate Visma Rate from 1 to 10?",
                    Description = "It is shown by default, until the collapse plugin adds the appropriate classes that we use to style each element. These classes control the overall appearance, as well as the showing and hiding via CSS transitions. You can modify any of this with custom CSS or overriding our default variables. It's also worth noting that just about any HTML can go within the .accordion-body, though the transition does limit overflow\r\n",
                    Active = true,
                    ReviewItemTypeId = 1,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now
                },
                new ReviewItem
                {
                    Id = 2,
                    Title = "Where you will be after 5 years?",
                    Description = "Dividers are automatically added in CSS through ::before and content. They can be changed by modifying a local CSS custom property --bs-breadcrumb-divider, or through the $breadcrumb-divider Sass variable — and $breadcrumb-divider-flipped for its RTL counterpart, if needed. We default to our Sass variable, which is set as a fallback to the custom property. This way, you get a global divider that you can override without recompiling CSS at any time.",
                    Active = true,
                    ReviewItemTypeId = 1,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now
                },
                new ReviewItem
                {
                    Id = 3,
                    Title = "Tell me about your self.",
                    Description = "Cards are built with as little markup and styles as possible, but still manage to deliver a ton of control and customization. Built with flexbox, they offer easy alignment and mix well with other Bootstrap components. They have no margin by default, so use spacing utilities as needed.\r\n\r\nBelow is an example of a basic card with mixed content and a fixed width. Cards have no fixed width to start, so they’ll naturally fill the full width of its parent element. This is easily customized with our various sizing options.",
                    Active = true,
                    ReviewItemTypeId = 1,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now
                },
                new ReviewItem
                {
                    Id = 4,
                    Title = "Which countries you have been so far?",
                    Description = "We use a large block of connected links for our pagination, making links hard to miss and easily scalable—all while providing large hit areas. Pagination is built with list HTML elements so screen readers can announce the number of available links. Use a wrapping <nav> element to identify it as a navigation section to screen readers and other assistive technologies.\r\n",
                    Active = true,
                    ReviewItemTypeId = 1,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now
                },
                new ReviewItem
                {
                    Id = 5,
                    Title = "What is your name?",
                    Description = "We use a large block of connected links for our pagination, making links hard to miss and easily scalable—all while providing large hit areas. Pagination is built with list HTML elements so screen readers can announce the number of available links. Use a wrapping <nav> element to identify it as a navigation section to screen readers and other assistive technologies.",
                    Active = true,
                    ReviewItemTypeId = 1,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now
                }
            );
    }
}
