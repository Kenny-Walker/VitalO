using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace VitalO.MachineLearning
{
    public sealed class VitalOSampleGenerator
    {
        public const long MaxTotalRows = 10_000_000;
        private const int BucketCount = 43;

        private static readonly string[] Banks = ["GTBank", "Access Bank", "Zenith Bank", "UBA", "First Bank", "Kuda"];
        private static readonly string[] Businesses = ["Apex Supplies", "MedPlus Hub", "Lagos Fresh Mart", "Prime Logistics", "CarePoint Clinic"];
        private static readonly string[] CustomerStatuses = ["Unverified", "Verified"];
        private static readonly string[] ComplaintDetails =
        [
            "Order arrived damaged and seal was broken",
            "Delayed delivery past scheduled window",
            "Wrong item packed in customer order",
            "Account transfer receipt missing in app",
            "Unable to verify NIN during onboarding"
        ];
        private static readonly string[] EmailTitles =
        [
            "Monthly statement ready",
            "Scheduled account review reminder",
            "Action required: profile verification",
            "Weekly operations digest"
        ];
        private static readonly string[] MessagePrompts =
        [
            "Compare two savings plans for my store",
            "Suggest ways to reduce monthly operating costs",
            "Remind me to follow up on pending customer tickets",
            "How many unread alerts do I have today?"
        ];
        private static readonly string[] NotificationEntities =
        [
            "Account", "Expense", "Income", "PAYE", "PaySlip", "Revenue", "Salary", "Sale",
            "StoreSupplier", "Supplier", "Tax", "TaxRate", "Announcement", "Employee",
            "EmployeeAccount", "EmployeeTeam", "Meeting", "StoreEmployee", "Team",
            "BioData", "Card", "Chat", "Complaint", "Customer", "Email", "Message",
            "Metric", "Order", "OrderOTC", "Product", "Store", "State", "Region",
            "Token", "Transaction", "TransactionVAT", "VAT", "Delivery", "Task"
        ];
        private static readonly string[] ProductNames =
        [
            "Amoxicillin 500mg Pack", "Digital BP Monitor", "Organic Olive Oil 1L",
            "Thermal Receipt Printer", "Barcode Scanner USB", "Vitamin D3 Capsules"
        ];
        private static readonly string[] ProductTypes = ["Medication", "Equipment", "FAS", "MAS", "PCH", "BC", "Convenience"];
        private static readonly string[] StoreNames = ["Lekki Flagship", "Ikeja Hub", "Abuja Central", "Yaba Express", "VI Outlet"];
        private static readonly string[] States = ["Lagos", "Abuja FCT", "Rivers", "Kano", "Oyo"];
        private static readonly string[] Regions = ["Island", "Mainland", "North Central", "South South", "South West"];
        private static readonly string[] TokenFunctions = ["PasswordReset", "Verification"];
        private static readonly double[] VatRates = [0.0, 5.0, 7.5, 10.0];
        private static readonly string[] ExpenseNotes =
        [
            "Restock packaging cartons and tape",
            "Generator diesel refill for store",
            "Utility bill and POS paper rolls",
            "Supplier delivery dispatch fee"
        ];
        private static readonly string[] IncomeNotes =
        [
            "Daily walk-in retail sales",
            "Bulk wholesale order settlement",
            "Online storefront checkout payout"
        ];
        private static readonly string[] EmployeeTypes =
        [
            "CEO", "CFO", "HOO", "Director", "Manager", "Pharmacist",
            "Cashier", "Attendant", "Accountant", "Marketing", "Adhoc"
        ];
        private static readonly string[] Quarters = ["Q1", "Q2", "Q3", "Q4"];
        private static readonly string[] Suppliers =
        [
            "Crown Pharma Distributors", "WestCoast Agro Ltd", "Metro Packaging Co",
            "Delta ColdChain Supply", "Atlas Office Systems"
        ];
        private static readonly string[] TeamTypes = ["Board", "Marketing", "Finance", "Acquisition", "HR", "General"];
        private static readonly string[] TaskStatuses = ["Pending", "Completed", "Cancelled"];
        private static readonly string[] MeetingPurposes =
        [
            "Weekly store KPI review",
            "Supplier SLA reconciliation",
            "Quarterly tax & payroll check",
            "Inventory stockout triage"
        ];
        private static readonly string[] Announcements =
        [
            "Shift handover starts 15 minutes early on Monday",
            "Updated POS receipt template deployed",
            "Stock count scheduled for closing hour"
        ];

        public async Task<IReadOnlyList<string>> GenerateShardedJsonlAsync(
            string outputDirectory,
            long totalRows = 1_000_000,
            int rowsPerShard = 500_000,
            int baseSeed = 42,
            CancellationToken cancellationToken = default)
        {
            if (totalRows <= 0) throw new ArgumentOutOfRangeException(nameof(totalRows));
            if (rowsPerShard <= 0) throw new ArgumentOutOfRangeException(nameof(rowsPerShard));

            long cappedRows = Math.Min(totalRows, MaxTotalRows);
            Directory.CreateDirectory(outputDirectory);

            int shardCount = (int)((cappedRows + rowsPerShard - 1) / rowsPerShard);
            var shardPaths = new List<string>(shardCount);
            long remaining = cappedRows;

            for (int shardIndex = 0; shardIndex < shardCount; shardIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                long rowsInThisShard = Math.Min(rowsPerShard, remaining);
                remaining -= rowsInThisShard;

                string shardPath = Path.Combine(outputDirectory, $"vitalo-samples-{shardIndex:D4}.jsonl");
                shardPaths.Add(shardPath);

                await WriteJsonlShardAsync(
                    shardPath,
                    rowsInThisShard,
                    seed: unchecked(baseSeed * 397 + shardIndex),
                    cancellationToken);
            }

            return shardPaths;
        }

        public static async IAsyncEnumerable<VitalOClassificationInput> ReadShardsAsync(
            IEnumerable<string> shardPaths,
            long? maxRows = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            long yielded = 0;

            foreach (string path in shardPaths.OrderBy(p => p, StringComparer.Ordinal))
            {
                if (!File.Exists(path)) continue;

                await using var stream = new FileStream(
                    path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 18, useAsync: true);
                using var reader = new StreamReader(stream, Encoding.UTF8);

                while (!reader.EndOfStream)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    string? line = await reader.ReadLineAsync(cancellationToken);
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var sample = JsonSerializer.Deserialize<VitalOClassificationInput>(line);
                    if (sample is null) continue;

                    yield return sample;
                    yielded++;

                    if (maxRows.HasValue && yielded >= maxRows.Value)
                        yield break;
                }
            }
        }

        private static async Task WriteJsonlShardAsync(
            string outputPath,
            long rowCount,
            int seed,
            CancellationToken cancellationToken)
        {
            var rng = new Random(seed);

            await using var stream = new FileStream(
                outputPath, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 18, useAsync: true);
            await using var writer = new StreamWriter(stream, new UTF8Encoding(false));

            for (long i = 0; i < rowCount; i++)
            {
                VitalOClassificationInput sample = CreateSample(rng, (int)(i % BucketCount));
                await writer.WriteLineAsync(JsonSerializer.Serialize(sample).AsMemory(), cancellationToken);

                if (i > 0 && i % 250_000 == 0)
                    await writer.FlushAsync(cancellationToken);
            }

            await writer.FlushAsync(cancellationToken);
        }

        private static VitalOClassificationInput CreateSample(Random rng, int bucket)
        {
            string bank = Pick(rng, Banks);
            string business = Pick(rng, Businesses);
            string nuban = rng.NextInt64(1_000_000_000, 9_999_999_999).ToString(CultureInfo.InvariantCulture);
            double vatRate = Pick(rng, VatRates);
            double price = Math.Round(rng.NextDouble() * 149_500 + 500, 2);
            string quarter = Pick(rng, Quarters);
            string supplier = Pick(rng, Suppliers);

            return bucket switch
            {
                0 => new() { EntityType = "Account", Text = Perturb(rng, $"Settlement account for {business} at {bank} NUBAN {nuban}"), Amount = rng.Next(5_000, 2_500_000), Label = "BankingAccount" },
                1 => new() { EntityType = "EmployeeAccount", Text = Perturb(rng, $"Payroll payout account at {bank} ending {nuban[^4..]}"), Amount = rng.Next(45_000, 600_000), Label = "Payroll" },
                2 => new() { EntityType = "BioData", Text = Perturb(rng, $"Vitals check BP {rng.Next(105, 155)}/{rng.Next(65, 100)} SpO2 {rng.Next(94, 100)}% HR {rng.Next(58, 110)}"), Amount = rng.Next(58, 110), Label = "HealthVitals" },
                3 => new() { EntityType = "Card", Text = Perturb(rng, $"Payment card ending {rng.Next(1000, 9999)} exp {rng.Next(1, 13):00}/{rng.Next(26, 32)}"), Amount = rng.Next(1_000, 250_000), Label = "CardBilling" },
                4 => new() { EntityType = "Chat", Text = Perturb(rng, Pick(rng, MessagePrompts)), Amount = 0f, Label = "AssistantQuery" },
                5 => new() { EntityType = "Complaint", Text = Perturb(rng, Pick(rng, ComplaintDetails)), Amount = rng.Next(0, 2), Label = "SupportTicket" },
                6 => new() { EntityType = "Customer", Text = Perturb(rng, $"Customer KYC record status {Pick(rng, CustomerStatuses)} NIN verified"), Amount = 0f, Label = "CustomerProfile" },
                7 => new() { EntityType = "Email", Text = Perturb(rng, $"{Pick(rng, EmailTitles)} scheduled delivery"), Amount = 0f, Label = "EmailCampaign" },
                8 => new() { EntityType = "Metric", Text = Perturb(rng, $"Body metric height {rng.Next(150, 195)}cm weight {rng.Next(48, 115)}kg BMI {rng.Next(18, 36)}"), Amount = rng.Next(18, 36), Label = "HealthMetric" },
                9 => new() { EntityType = "Notification", Text = Perturb(rng, $"Alert for {Pick(rng, NotificationEntities)} entity pending review"), Amount = 0f, Label = "SystemAlert" },
                10 => new() { EntityType = "Order", Text = Perturb(rng, $"Order ORD-{rng.Next(10000, 99999)} at {Pick(rng, StoreNames)} paid delivery pending"), Amount = (float)price, Label = "OrderFulfillment" },
                11 => new() { EntityType = "OrderOTC", Text = Perturb(rng, $"Over-the-counter order OTC-{rng.Next(10000, 99999)} VAT {vatRate}% cleared"), Amount = (float)price, Label = "CounterSale" },
                12 => new() { EntityType = "OrderProduct", Text = Perturb(rng, $"Line item {Pick(rng, ProductNames)} qty {rng.Next(1, 25)} in order"), Amount = rng.Next(1, 25), Label = "OrderLineItem" },
                13 => new() { EntityType = "OrderOTCProduct", Text = Perturb(rng, $"OTC line item {Pick(rng, ProductNames)} qty {rng.Next(1, 12)}"), Amount = rng.Next(1, 12), Label = "CounterLineItem" },
                14 => new() { EntityType = "Owner", Text = Perturb(rng, $"Business owner profile linked to {business}"), Amount = 0f, Label = "OwnershipRecord" },
                15 => new() { EntityType = "Product", Text = Perturb(rng, $"{Pick(rng, ProductNames)} type {Pick(rng, ProductTypes)} stock {rng.Next(0, 500)}"), Amount = (float)price, Label = "CatalogProduct" },
                16 => new() { EntityType = "Store", Text = Perturb(rng, $"Store {Pick(rng, StoreNames)} in {Pick(rng, States)} with active bank account"), Amount = 0f, Label = "StoreLocation" },
                17 => new() { EntityType = "Territory", Text = Perturb(rng, $"State {Pick(rng, States)} region {Pick(rng, Regions)} coverage"), Amount = 0f, Label = "TerritoryCoverage" },
                18 => new() { EntityType = "Token", Text = Perturb(rng, $"Security token function {Pick(rng, TokenFunctions)} active window"), Amount = 0f, Label = "SecurityToken" },
                19 => new() { EntityType = "Transaction", Text = Perturb(rng, $"Payment ref TX-{rng.Next(100000, 999999)} VAT {vatRate}% settled"), Amount = (float)price, Label = "PaymentTransaction" },
                20 => new() { EntityType = "TransactionVAT", Text = Perturb(rng, $"Tax rule effective VAT rate {vatRate}%"), Amount = (float)vatRate, Label = "TaxConfig" },
                21 => new() { EntityType = "Expense", Text = Perturb(rng, $"Expense from {supplier}: {Pick(rng, ExpenseNotes)}"), Amount = (float)price, Label = "OperatingExpense" },
                22 => new() { EntityType = "Income", Text = Perturb(rng, $"Income at {Pick(rng, StoreNames)}: {Pick(rng, IncomeNotes)}"), Amount = (float)price, Label = "RevenueIncome" },
                23 => new() { EntityType = "PAYE", Text = Perturb(rng, $"PAYE tax band for {Pick(rng, EmployeeTypes)} rate {rng.Next(5, 25)}%"), Amount = rng.Next(5, 25), Label = "PayrollTaxRule" },
                24 => new() { EntityType = "PaySlip", Text = Perturb(rng, $"Employee payslip for {Pick(rng, StoreNames)} staff paid status"), Amount = rng.Next(60_000, 850_000), Label = "Payroll" },
                25 => new() { EntityType = "Revenue", Text = Perturb(rng, $"Revenue summary {quarter} monthly and annual ledger"), Amount = rng.Next(250_000, 12_000_000), Label = "FinancialReporting" },
                26 => new() { EntityType = "Salary", Text = Perturb(rng, $"Salary structure with PAYE deduction and net pay"), Amount = rng.Next(60_000, 850_000), Label = "Payroll" },
                27 => new() { EntityType = "Sale", Text = Perturb(rng, $"Sales snapshot for {Pick(rng, ProductNames)} units {rng.Next(1, 150)}"), Amount = (float)price, Label = "SalesSummary" },
                28 => new() { EntityType = "StoreSupplier", Text = Perturb(rng, $"Store {Pick(rng, StoreNames)} mapped to supplier {supplier}"), Amount = 0f, Label = "SupplyChainLink" },
                29 => new() { EntityType = "Supplier", Text = Perturb(rng, $"Vendor profile {supplier} active procurement contact"), Amount = 0f, Label = "SupplierProfile" },
                30 => new() { EntityType = "Tax", Text = Perturb(rng, $"Tax filing {quarter} VAT WHT development levy assessment"), Amount = (float)Math.Round(price * 0.12, 2), Label = "TaxFiling" },
                31 => new() { EntityType = "TaxRate", Text = Perturb(rng, $"Current tax rates CIT 30% DL 4% VAT {vatRate}% WHT 10% CGT 10%"), Amount = (float)vatRate, Label = "TaxConfig" },
                32 => new() { EntityType = "Announcement", Text = Perturb(rng, $"Team announcement: {Pick(rng, Announcements)}"), Amount = 0f, Label = "TeamCommunication" },
                33 => new() { EntityType = "Delivery", Text = Perturb(rng, $"Order delivery at {Pick(rng, StoreNames)} dispatch status pending"), Amount = (float)price, Label = "OrderFulfillment" },
                34 => new() { EntityType = "Employee", Text = Perturb(rng, $"Employee role {Pick(rng, EmployeeTypes)} assigned to {Pick(rng, StoreNames)}"), Amount = rng.Next(60_000, 850_000), Label = "StaffProfile" },
                35 => new() { EntityType = "EmployeeTeam", Text = Perturb(rng, $"Team membership mapping employee to {Pick(rng, TeamTypes)} team"), Amount = 0f, Label = "TeamMembership" },
                36 => new() { EntityType = "Meeting", Text = Perturb(rng, $"Scheduled meeting: {Pick(rng, MeetingPurposes)}"), Amount = 0f, Label = "TeamScheduling" },
                37 => new() { EntityType = "StoreEmployee", Text = Perturb(rng, $"Store {Pick(rng, StoreNames)} staff assignment active"), Amount = 0f, Label = "StaffProfile" },
                38 => new() { EntityType = "Task", Text = Perturb(rng, $"Operational task status {Pick(rng, TaskStatuses)} due soon"), Amount = 0f, Label = "TaskManagement" },
                39 => new() { EntityType = "Team", Text = Perturb(rng, $"Team {Pick(rng, TeamTypes)} workspace active"), Amount = 0f, Label = "TeamWorkspace" },
                40 => new() { EntityType = "WorkerTeamChat", Text = Perturb(rng, $"Team chat for {Pick(rng, TeamTypes)} active with staff members"), Amount = 0f, Label = "TeamCommunication" },
                41 => new() { EntityType = "WorkerChatMembers", Text = Perturb(rng, $"Workspace member in {Pick(rng, StoreNames)} team channel"), Amount = 0f, Label = "TeamMembership" },
                _ => new() { EntityType = "WorkerMessage", Text = Perturb(rng, $"Internal staff dispatch in {Pick(rng, TeamTypes)} chat"), Amount = 0f, Label = "TeamCommunication" }
            };
        }

        private static string Perturb(Random rng, string text)
        {
            double roll = rng.NextDouble();
            if (roll < 0.15) return text.ToLowerInvariant();
            if (roll < 0.25 && text.Length > 12)
            {
                int idx = rng.Next(1, text.Length - 1);
                return string.Concat(text.AsSpan(0, idx), text.AsSpan(idx + 1));
            }
            return text;
        }

        private static T Pick<T>(Random rng, T[] items) => items[rng.Next(items.Length)];
    }
}