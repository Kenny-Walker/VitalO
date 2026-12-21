using VitalO.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VitalO.Entities.Finance;
using VitalO.Entities.Workers;
using VitalO.Entities.Identity;

namespace VitalO.Context
{
    public class VitalOContext : DbContext
    {
        public VitalOContext(DbContextOptions<VitalOContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<AIModel> AIModels { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<BioData> BioDatas { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Email> Emails { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Token> Tokens { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<Team> Accounting { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderOTC> OrderOTCs { get; set; }
        public DbSet<TransactionVAT> TransactionVATs { get; set; }
        public DbSet<VAT> VATs { get; set; }
        public DbSet<EmployeeAccount> EmployeeAccounts { get; set; }
        public DbSet<StoreEmployee> StoreEmployees { get; set; }
        public DbSet<PAYE> PAYEs { get; set; }
        public DbSet<Revenue> Revenues { get; set; }
        public DbSet<TaxRate> TaxRates { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Meeting> Meetings { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<EmployeeTeam> EmployeeTeams { get; set; }
        public DbSet<Metric> Metrics { get; set; }
        public DbSet<PaySlip> PaySlips { get; set; }
        public DbSet<StoreSupplier> StoreSuppliers { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<Tasks> Tasks { get; set; }
        public DbSet<WorkerChat> WorkerChats { get; set; }
        public DbSet<WorkerChatMembers> WorkerChatMembers { get; set; }
        public DbSet<WorkerMessage> WorkerMessages { get; set; }
        public DbSet<WorkerTeamMessage> WorkerTeamMessages { get; set; }
        public DbSet<WorkerTeamChat> WorkerTeamChats { get; set; }
        public DbSet<AIModelLineage> AIModelLineages { get; set; }
        public DbSet<AIKnowledgeItem> AIKnowledgeItems { get; set; }
        public DbSet<AIInteractionLog> AIInteractionLogs { get; set; }
        public DbSet<AIKnowledgeChunk> AIKnowledgeChunks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AIModel>(entity =>
            {
                entity.HasOne(m => m.ParentModel)
                      .WithMany()
                      .HasForeignKey(m => m.ParentModelId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AIModelLineage>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => new { x.ChildModelId, x.ParentModelId }).IsUnique();
                entity.Property(x => x.Weight).HasColumnType("decimal(6,4)");

                entity.HasOne(x => x.ParentModel)
                      .WithMany(m => m.ChildLineages)
                      .HasForeignKey(x => x.ParentModelId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.ChildModel)
                      .WithMany(m => m.ParentLineages)
                      .HasForeignKey(x => x.ChildModelId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}