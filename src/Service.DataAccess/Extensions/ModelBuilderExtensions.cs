using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Model;

namespace Service.DataAccess.Extensions
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Business>().HasData(SeedData.Businesses);
            modelBuilder.Entity<User>().HasData(SeedData.Users);
            //modelBuilder.Entity<Brand>().HasData(SeedData.Brands);
           // modelBuilder.Entity<AttributeName>().HasData(SeedData.AttributeNames);
            //modelBuilder.Entity<AttributeValue>().HasData(SeedData.AttributeValues);
            //modelBuilder.Entity<Category>().HasData(SeedData.Categories);
            //modelBuilder.Entity<CategoryAttribute>().HasData(SeedData.CategoryAttributes);

            modelBuilder.Entity<Provider>().HasData(SeedData.Providers);
            modelBuilder.Entity<ProcessingTemplate>().HasData(SeedData.Templates);

            //modelBuilder.Entity<Product>().HasData(SeedData.Products);
            modelBuilder.Entity<Market>().HasData(SeedData.Markets);
        }


        public static void AddIndex(this ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Brand>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<Brand>().HasIndex(c => c.ReferenceId).IsUnique();

            //modelBuilder.Entity<Product>().HasAlternateKey(c => c.Name);
            modelBuilder.Entity<Product>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<Product>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Category>().HasAlternateKey(c => c.Name);
            modelBuilder.Entity<Category>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Provider>().HasAlternateKey(c => c.Name);
            modelBuilder.Entity<Provider>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<AttributeName>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Edition>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<Specification>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<EditionAttribute>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<SpecificationAttribute>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<Link>().HasAlternateKey(c => c.ReferenceId);


            modelBuilder.Entity<AttributeValue>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<CategoryAttribute>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<RawPrice>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<LinkActivity>().HasAlternateKey(c => c.ReferenceId);


            modelBuilder.Entity<BrandHourly>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<EditionDaily>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<EditionHourly>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<EditionMonthly>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<SpecificationDaily>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<SpecificationHourly>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<SpecificationMonthly>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Business>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Business>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<User>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<User>().HasAlternateKey(c => c.ExternalReferenceId);

            modelBuilder.Entity<WatchList>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<WatchList>().HasIndex(c => c.UserId).IsUnique();

            modelBuilder.Entity<Market>().HasAlternateKey(c => c.Name);
            modelBuilder.Entity<Market>().HasAlternateKey(c => c.ReferenceId);

            ///Manay-to-manay
            modelBuilder.Entity<WatchListEditions>().HasKey(t => new { t.WatchListId, t.EditionId});

            modelBuilder.Entity<PostTopic>().HasKey(t => new { t.PostId, t.TopicId });
            modelBuilder.Entity<UserTopic>().HasKey(t => new { t.UserId, t.TopicId });

            modelBuilder.Entity<AttendeeInfo>().HasIndex(c => c.ReferenceId).IsUnique();

            modelBuilder.Entity<UserFollowing>().HasKey(t => new { t.UserId, t.FollowingId });

            modelBuilder.Entity<UserBlock>().HasKey(t => new { t.UserId, t.BlockedUserId });


            ///https://stackoverflow.com/questions/49214748/many-to-many-self-referencing-relationship
            ///https://stackoverflow.com/questions/39728016/self-referencing-many-to-many-relations
            modelBuilder.Entity<UserFollowing>()
                         .HasOne(pt => pt.Following)
                         .WithMany(p => p.Followers) // <--
                         .HasForeignKey(pt => pt.FollowingId)
                         .OnDelete(DeleteBehavior.Restrict); // see the note at the end

            modelBuilder.Entity<UserFollowing>()
                        .HasOne(pt => pt.User)
                        .WithMany(t => t.Followings)
                        .HasForeignKey(pt => pt.UserId);


            ///https://stackoverflow.com/a/54401037/397167
            modelBuilder.Entity<UserBlock>()
             .HasOne(pt => pt.BlockedUser)
             .WithMany()
             .HasForeignKey(pt => pt.BlockedUserId)
             .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<UserBlock>()
                        .HasOne(pt => pt.User)
                        .WithMany(t => t.UserBlocks)
                        .HasForeignKey(pt => pt.UserId);


            modelBuilder.Entity<SocialSummary>().HasIndex(c => c.UserId).IsUnique();


            modelBuilder.Entity<PostMention>().HasKey(t => new { t.PostId, t.UserId });

        }


        public static void AddView(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RawPriceSpecHourly>().HasNoKey().ToView(nameof(RawPriceSpecHourly));
            modelBuilder.Entity<RawPriceSpecDaily>().HasNoKey().ToView(nameof(RawPriceSpecDaily));
            modelBuilder.Entity<RawPriceSpecMonthly>().HasNoKey().ToView(nameof(RawPriceSpecMonthly));
            modelBuilder.Entity<RawPriceBrandHourly>().HasNoKey().ToView(nameof(RawPriceBrandHourly));
            modelBuilder.Entity<LinkStatistics>().HasNoKey().ToView(nameof(LinkStatistics));
            modelBuilder.Entity<CountResult>().HasNoKey().ToView(nameof(CountResult));

            modelBuilder.Entity<LinksStatus>().HasNoKey().ToView(nameof(LinksStatus));
        }
    }
}
