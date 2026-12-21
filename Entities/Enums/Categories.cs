namespace VitalO.Entities.Enums
{
    public enum UserType
    {
        Owner = 1, Employee = 2, Customer = 3, 
    }
    public enum EmployeeType
    {
        CEO = 1, CFO, HOO, Director, Adminitrator, SoftwareEngineer, Marketing, Acquisition, Accountant, SMM, Manager, Pharmacist, Attendant, Cashier, Adhoc
    }
    public enum CustomerStatus
    {
        Unverified = 1, Verified = 2
    }
    public enum EntityType
    {
        Account = 1, Expense, Income, PAYE, PaySlip, Revenue, Salary, Sale, StoreSupplier, Supplier, Tax, TaxRate, 
        User, Announcement, Employee, EmployeeAccount, EmployeeTeam, Meeting, StoreEmployee, Team, AIModel, BioData, Card, Chat,
        Complaint, Customer, Email, Message, Metric, Order, OrderOTC, Product, Store, State, Region, Token, Transaction, TransactionVAT, VAT, Delivery, 
        Task, WorkerTeamChat, WorkerTeamMessage, WorkerChatMembers, WorkerMessage
    }
    public enum ProductType
    {
        Medication = 1, Equipment, FAS, MAS, PCH, BC, Convenience
    }
    public enum TeamType
    {
        Board = 1, Marketing, Finance, Acquisition, HR, General
    }
    public enum TokenPass
    {
        Active = 1, Inactive = 2
    }
    public enum TokenFunction
    {
        PasswordReset = 1, Verification
    }
    public enum TransactionType
    {
        ePayment = 1, Cash
    }
    public enum DeliveryType
    {
        HomeDelivery = 1, PickUp
    }
    public enum StatusTask
    {
        Pending = 1, Completed, Cancelled
    }
}
