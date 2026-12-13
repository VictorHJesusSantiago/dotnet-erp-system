using ERP.Infrastructure.Data;
using ERP.Infrastructure.Interceptors;
using ERP.Infrastructure.Repositories;
using ERP.Infrastructure.Services.Email;
using ERP.Infrastructure.Services.Cache;
using ERP.Infrastructure.Services.Notification;
using ERP.Infrastructure.Services.FileStorage;
using ERP.Infrastructure.Services.PDF;
using ERP.Infrastructure.Services.Export;
using ERP.Infrastructure.Services.SMS;
using ERP.Infrastructure.Services.Encryption;
using ERP.Infrastructure.Services.Reporting;
using ERP.Infrastructure.Services.Logging;
using ERP.Infrastructure.Services.Integration;
using ERP.Infrastructure.Services.Workflow;
using ERP.Infrastructure.Services.Search;
using ERP.Infrastructure.Services.Barcode;
using ERP.Infrastructure.Services.Print;
using ERP.Infrastructure.Services.Approval;
using ERP.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Connection string 'DefaultConnection' must be configured outside source control.");

        services.AddScoped<AuditingInterceptor>();
        services.AddScoped<SoftDeleteInterceptor>();
        services.AddScoped<CachingInterceptor>();
        services.AddScoped<LoggingInterceptor>();
        services.AddScoped<ConcurrencyInterceptor>();
        services.AddScoped<DomainEventsInterceptor>();
        services.AddScoped<PerformanceInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(
                sp.GetRequiredService<AuditingInterceptor>(),
                sp.GetRequiredService<SoftDeleteInterceptor>(),
                sp.GetRequiredService<CachingInterceptor>(),
                sp.GetRequiredService<LoggingInterceptor>(),
                sp.GetRequiredService<DomainEventsInterceptor>()
            );
            options.UseSqlServer(connectionString);
        });

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IJournalEntryRepository, JournalEntryRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IExternalSystemRepository, ExternalSystemRepository>();
        services.AddScoped<ISyncLogRepository, SyncLogRepository>();
        services.AddScoped<IStockRepository, StockRepository>();
        services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
        services.AddScoped<ILeadRepository, LeadRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();

        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        services.Configure<FileStorageSettings>(configuration.GetSection("FileStorageSettings"));

        services.AddHttpClient<IIntegrationService, IntegrationService>();

        services.AddScoped<IEmailService, EmailService>();
        services.AddSingleton<ICacheService, CacheService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IPDFService, PDFService>();
        services.AddScoped<IExportService, ExportService>();
        services.AddScoped<ISMSService, SMSService>();
        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<IReportingService, ReportingService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IWorkflowService, WorkflowService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<IBarcodeService, BarcodeService>();
        services.AddScoped<IPrintService, PrintService>();
        services.AddScoped<IApprovalService, ApprovalService>();

        return services;
    }
}
