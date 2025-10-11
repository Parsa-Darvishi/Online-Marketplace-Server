using HotChocolate.Authorization;
using OnlineMarketplace.Api.GraphQL.Commons;
using OnlineMarketplace.Application.Helper;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using System.Threading;

namespace OnlineMarketplace.Api.GraphQL.Mutations;

[MutationType]
public static class ImageMutations
{
    [Authorize]
    [UseMutationConvention(
        InputArgumentName = "input",
        PayloadFieldName = "result")]
    public static async Task<FieldResult<FileUploadPayload>> UploadImageAsync(
        UploadKind kind,
        IFile file,
        [Service] IImageStorageService imageService,
        CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var path = await imageService.SaveImageAsync(kind, file.Name, stream, ct);

        return new FileUploadPayload(path);
    }
}
