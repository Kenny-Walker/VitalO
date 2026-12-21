using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using System.Threading.RateLimiting;
using VitalO;
using VitalO.Authentication;
using VitalO.Context;
using VitalO.Implementations.Repo;
using VitalO.Implementations.Service;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Jobs;
using VitalO.MachineLearning;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(x => x.AddPolicy("Policies", c =>
{
    c.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
}));
// Add Repos to the container.
builder.Services.AddScoped<IAccountRepo, AccountRepo>();
builder.Services.AddScoped<IEmployeeAccountRepo, EmployeeAccountRepo>();
builder.Services.AddScoped<IAIModelRepo, AIModelRepo>();
builder.Services.AddScoped<IAnnouncementRepo, AnnouncementRepo>();
builder.Services.AddScoped<IBioDataRepo, BioDataRepo>();
builder.Services.AddScoped<ICardRepo, CardRepo>();
builder.Services.AddScoped<IChatRepo, ChatRepo>();
builder.Services.AddScoped<IComplaintRepo, ComplaintRepo>();
builder.Services.AddScoped<ICustomerRepo, CustomerRepo>();
builder.Services.AddScoped<IDeliveryRepo, DeliveryRepo>();
builder.Services.AddScoped<IEmailRepo, EmailRepo>();
builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
builder.Services.AddScoped<IEmployeeTeamRepo, EmployeeTeamRepo>();
builder.Services.AddScoped<IExpenseRepo, ExpenseRepo>();
builder.Services.AddScoped<IIncomeRepo, IncomeRepo>();
builder.Services.AddScoped<IMeetingRepo, MeetingRepo>();
builder.Services.AddScoped<IMessageRepo, MessageRepo>();
builder.Services.AddScoped<IMetricRepo, MetricRepo>();
builder.Services.AddScoped<INotificationRepo, NotificationRepo>();
builder.Services.AddScoped<IOrderRepo, OrderRepo>();
builder.Services.AddScoped<IOrderOTCRepo, OrderOTCRepo>();
builder.Services.AddScoped<IOwnerRepo, OwnerRepo>();
builder.Services.AddScoped<IPAYERepo, PAYERepo>();
builder.Services.AddScoped<IPaySlipRepo, PaySlipRepo>();
builder.Services.AddScoped<IOrderProductRepo, OrderProductRepo>();
builder.Services.AddScoped<IOrderOTCProductRepo, OrderOTCProductRepo>();
builder.Services.AddScoped<IProductRepo, ProductRepo>();
builder.Services.AddScoped<IRevenueRepo, RevenueRepo>();
builder.Services.AddScoped<ISalaryRepo, SalaryRepo>();
builder.Services.AddScoped<ISaleRepo, SaleRepo>();
builder.Services.AddScoped<IStoreEmployeeRepo, StoreEmployeeRepo>();
builder.Services.AddScoped<IStoreRepo, StoreRepo>();
builder.Services.AddScoped<IStoreSupplierRepo, StoreSupplierRepo>();
builder.Services.AddScoped<ISupplierRepo, SupplierRepo>();
builder.Services.AddScoped<ITaskRepo, TaskRepo>();
builder.Services.AddScoped<ITaxRateRepo, TaxRateRepo>();
builder.Services.AddScoped<ITaxRepo, TaxRepo>();
builder.Services.AddScoped<ITeamRepo, TeamRepo>();
builder.Services.AddScoped<IStateRepo, StateRepo>();
builder.Services.AddScoped<IRegionRepo, RegionRepo>();
builder.Services.AddScoped<ITokenRepo, TokenRepo>();
builder.Services.AddScoped<ITransactionRepo, TransactionRepo>();
builder.Services.AddScoped<ITransactionVATRepo, TransactionVATRepo>();
builder.Services.AddScoped<IVATRepo, VATRepo>();
builder.Services.AddScoped<IWorkerChatRepo, WorkerChatRepo>();
builder.Services.AddScoped<IWorkerMessageRepo, WorkerMessageRepo>();
builder.Services.AddScoped<IWorkerChatMemberRepo, WorkerChatMemberRepo>();
builder.Services.AddScoped<IWorkerTeamChatRepo, WorkerTeamChatRepo>();
builder.Services.AddScoped<IWorkerTeamMessageRepo, WorkerTeamMessageRepo>();
builder.Services.AddScoped<IUserRepo, UserRepo>();
// Add Services to the container
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IEmployeeAccountService, EmployeeAccountService>();
builder.Services.AddScoped<IAIModelService, AIModelService>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
builder.Services.AddScoped<IBioDataService, BioDataService>();
builder.Services.AddScoped<ICardService, CardService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IDeliveryService, DeliveryService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmployeeTeamService, EmployeeTeamService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IIncomeService, IncomeService>();
builder.Services.AddScoped<IMeetingService, MeetingService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IMetricService, MetricService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderOTCService, OrderOTCService>();
builder.Services.AddScoped<IOwnerService, OwnerService>();
builder.Services.AddScoped<IPAYEService, PAYEService>();
builder.Services.AddScoped<IPaySlipService, PaySlipService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IRevenueService, RevenueService>();
builder.Services.AddScoped<ISalaryService, SalaryService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IStoreEmployeeService, StoreEmployeeService>();
builder.Services.AddScoped<IStoreService, StoreService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<ITasksService, TaskService>();
builder.Services.AddScoped<ITaxRateService, TaxRateService>();
builder.Services.AddScoped<ITaxService, TaxService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<ITerritoriesService, TerritoriesService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<ITransactionVATService, TransactionVATService>();
builder.Services.AddScoped<IVATService, VATService>();
builder.Services.AddScoped<IWorkerMessageService, WorkerMessageService>();
builder.Services.AddScoped<IWorkerTeamMessageService, WorkerMessageService>();
builder.Services.AddScoped<IWorkerChatService, WorkerChatService>();
builder.Services.AddScoped<IWorkerTeamChatService, WorkerTeamChatService>();
builder.Services.AddScoped<IWorkerChatMembersService, WorkerTeamChatService>();
builder.Services.AddScoped<IWorkerChatAiService, WorkerChatAiService>();
builder.Services.AddScoped<IKnowledgeRetrieverService, KnowledgeRetrieverService>();
builder.Services.AddScoped<IJWTAuthentication, JWTAuthentication>();
builder.Services.AddTransient<KnowledgeIndexingJob>();
builder.Services.AddHostedService<TaxServices>();
builder.Services.AddHostedService<TokenServices>();
builder.Services.AddHostedService<MonthlyPayslipService>();
builder.Services.AddHostedService<QuarterlyRevenueServices>();
builder.Services.AddSingleton<VitalOSampleGenerator>();
builder.Services.AddSingleton<VitalOMlTrainer>();
builder.Services.AddSingleton<VitalOMlPredictor>();
builder.Services.AddScoped<VitalOMlTrainingRunner>();
builder.Services.AddTransient<MlCorpusJob>();
builder.Services.AddTransient<MlTrainingJob>();
builder.Services.AddScoped<HttpClient>(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient());
builder.Services.AddHttpContextAccessor();
var connectionString = builder.Configuration.GetConnectionString("VitalO");
builder.Services.AddDbContext<VitalOContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(x =>
{
    x.SwaggerDoc("v1", new OpenApiInfo { Title = "VitalO", Version = "v1" });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("VitalOPolicy", opt =>
    {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 50;
    });

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsync("Rate limit exceeded. Please try again later.");
    };
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VitalOContext>();
    await VitalO.Data.AiKnowledgeSeeder.SeedAsync(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
