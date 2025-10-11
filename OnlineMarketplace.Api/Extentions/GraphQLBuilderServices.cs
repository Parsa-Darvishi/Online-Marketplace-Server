using HotChocolate.Execution.Configuration;
using HotChocolate.Data;

namespace OnlineMarketplace.Api.Extentions;

public static class GraphQLBuilderServices
{
    public static IRequestExecutorBuilder RegisterGraphQlConventionns(
        this IRequestExecutorBuilder builder)
    {
        builder
            .InitializeOnStartup()
            .AddFiltering()
            .AddSorting()
            .AddProjections()
            .AddType<UploadType>()
            .AddApiTypes()
            .AddType<UploadType>()
            .AddApplicationTypes()
            

            .ModifyPagingOptions(opt =>
            {
                opt.DefaultPageSize = 10;
                opt.MaxPageSize = 100;
                opt.IncludeTotalCount = true;
                opt.AllowBackwardPagination = true;
            })

            .ModifyCostOptions(opt =>
            {
                opt.MaxFieldCost = 8000;
            });

        // تنظیمات اجرای Request
        builder = builder.ModifyRequestOptions(opt =>
        {
            // نمایش جزئیات خطا
            // Development => true (برای دیباگ)
            // Production => false (برای امنیت)
            opt.IncludeExceptionDetails = true;
        });

        // کویری های تو در تو 
        builder.AddMaxExecutionDepthRule(100);

        builder
            //.AddGlobalObjectIdentification()
            .AddMutationConventions()
            .AddQueryConventions();

        return builder;
    }
}
