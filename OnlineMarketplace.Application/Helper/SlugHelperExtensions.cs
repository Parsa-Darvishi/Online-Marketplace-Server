using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Helper;

    public static class SlugHelperExtensions
    {
        public static async Task<string> EnsureUniqueSlugAsync<T>(
            this IGenericRepository<T> repository,
            string baseSlug,
            int currentId,
            CancellationToken ct)
            where T : BaseModel
        {
            var slug = string.IsNullOrWhiteSpace(baseSlug) ? "BaseSlug" : baseSlug;
            var suffix = 1;

            while (await repository.GetAll()
                        .AnyAsync(e => EF.Property<string>(e, "Slug") == slug && e.Id != currentId, ct))
            {
                slug = $"{baseSlug}-{suffix++}";
            }

            return slug;
        }
    }



