using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TEST_TRPO.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<FinancialTransaction> FinancialTransactions { get; set; }

    public virtual DbSet<InsuranceEvent> InsuranceEvents { get; set; }

    public virtual DbSet<Policy> Policies { get; set; }

    public virtual DbSet<PolicyType> PolicyTypes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Template> Templates { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-HFUIGKR;Database= TRPO;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PK__CLIENT__1ED67F69A5F8D080");

            entity.ToTable("CLIENT");

            entity.Property(e => e.ClientId).HasColumnName("CLIENT_ID");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("FULL_NAME");
            entity.Property(e => e.Pasport)
                .HasMaxLength(20)
                .HasColumnName("PASPORT");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("PHONE");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__CONTRACT__3F5DFF149AD8AB0D");

            entity.ToTable("CONTRACT");

            entity.HasIndex(e => e.ContractNumber, "UQ__CONTRACT__F5E3846CFC5F2747").IsUnique();

            entity.Property(e => e.ContractId).HasColumnName("CONTRACT_ID");
            entity.Property(e => e.ContractNumber)
                .HasMaxLength(20)
                .HasColumnName("CONTRACT_NUMBER");
            entity.Property(e => e.PolicyId).HasColumnName("POLICY_ID");
            entity.Property(e => e.SigningDate).HasColumnName("SIGNING_DATE");
            entity.Property(e => e.TemplateId).HasColumnName("TEMPLATE_ID");

            entity.HasOne(d => d.Policy).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.PolicyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CONTRACT_POLICY");

            entity.HasOne(d => d.Template).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.TemplateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CONTRACT_TEMPLATE");
        });

        modelBuilder.Entity<FinancialTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__FINANCIA__16998B61D970DABA");

            entity.ToTable("FINANCIAL_TRANSACTION");

            entity.Property(e => e.TransactionId).HasColumnName("TRANSACTION_ID");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.ContractId).HasColumnName("CONTRACT_ID");
            entity.Property(e => e.TransactionDate).HasColumnName("TRANSACTION_DATE");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(20)
                .HasColumnName("TRANSACTION_TYPE");

            entity.HasOne(d => d.Contract).WithMany(p => p.FinancialTransactions)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FINANCIAL_TRANSACTION_CONTRACT");
        });

        modelBuilder.Entity<InsuranceEvent>(entity =>
        {
            entity.HasKey(e => e.EventId).HasName("PK__INSURANC__241A510C4C109419");

            entity.ToTable("INSURANCE_EVENT");

            entity.Property(e => e.EventId).HasColumnName("EVENT_ID");
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
            entity.Property(e => e.EventDate).HasColumnName("EVENT_DATE");
            entity.Property(e => e.PolicyId).HasColumnName("POLICY_ID");

            entity.HasOne(d => d.Policy).WithMany(p => p.InsuranceEvents)
                .HasForeignKey(d => d.PolicyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_INSURANCE_EVENT_POLICY");

            entity.HasMany(d => d.Transactions).WithMany(p => p.Events)
                .UsingEntity<Dictionary<string, object>>(
                    "Payment",
                    r => r.HasOne<FinancialTransaction>().WithMany()
                        .HasForeignKey("TransactionId")
                        .HasConstraintName("FK_PAYMENTS_FINANCIAL_TRANSACTION"),
                    l => l.HasOne<InsuranceEvent>().WithMany()
                        .HasForeignKey("EventId")
                        .HasConstraintName("FK_PAYMENTS_INSURANCE_EVENT"),
                    j =>
                    {
                        j.HasKey("EventId", "TransactionId").HasName("PK__PAYMENTS__2573C9BAB21CED30");
                        j.ToTable("PAYMENTS");
                        j.IndexerProperty<int>("EventId").HasColumnName("EVENT_ID");
                        j.IndexerProperty<int>("TransactionId").HasColumnName("TRANSACTION_ID");
                    });
        });

        modelBuilder.Entity<Policy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("PK__POLICY__90D231B2A2F09EE0");

            entity.ToTable("POLICY");

            entity.HasIndex(e => e.PolicyNumber, "UQ__POLICY__9B7C1AFDF19F7832").IsUnique();

            entity.Property(e => e.PolicyId).HasColumnName("POLICY_ID");
            entity.Property(e => e.ClientId).HasColumnName("CLIENT_ID");
            entity.Property(e => e.ConclusionDate).HasColumnName("CONCLUSION_DATE");
            entity.Property(e => e.EndDate).HasColumnName("END_DATE");
            entity.Property(e => e.InsuranceSum)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("INSURANCE_SUM");
            entity.Property(e => e.PolicyNumber)
                .HasMaxLength(20)
                .HasColumnName("POLICY_NUMBER");
            entity.Property(e => e.PolicyTypeId).HasColumnName("POLICY_TYPE_ID");
            entity.Property(e => e.StartDate).HasColumnName("START_DATE");
            entity.Property(e => e.UserId).HasColumnName("USER_ID");

            entity.HasOne(d => d.Client).WithMany(p => p.Policies)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_POLICY_CLIENT");

            entity.HasOne(d => d.PolicyType).WithMany(p => p.Policies)
                .HasForeignKey(d => d.PolicyTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_POLICY_POLICY_TYPE");

            entity.HasOne(d => d.User).WithMany(p => p.Policies)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_POLICY_USERS");
        });

        modelBuilder.Entity<PolicyType>(entity =>
        {
            entity.HasKey(e => e.PolicyTypeId).HasName("PK__POLICY_T__D15F77D823C9F51D");

            entity.ToTable("POLICY_TYPE");

            entity.Property(e => e.PolicyTypeId).HasColumnName("POLICY_TYPE_ID");
            entity.Property(e => e.BaseRate)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("BASE_RATE");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("CATEGORY");
            entity.Property(e => e.TypeName)
                .HasMaxLength(100)
                .HasColumnName("TYPE_NAME");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__ROLES__5AC4D2222293231D");

            entity.ToTable("ROLES");

            entity.HasIndex(e => e.RoleName, "UQ__ROLES__2B9B877E23DF6B0E").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("ROLE_ID");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("ROLE_NAME");
        });

        modelBuilder.Entity<Template>(entity =>
        {
            entity.HasKey(e => e.TemplateId).HasName("PK__TEMPLATE__BACD412F2CC6DC74");

            entity.ToTable("TEMPLATE");

            entity.Property(e => e.TemplateId).HasColumnName("TEMPLATE_ID");
            entity.Property(e => e.TemplateName)
                .HasMaxLength(100)
                .HasColumnName("TEMPLATE_NAME");
            entity.Property(e => e.Version)
                .HasMaxLength(10)
                .HasColumnName("VERSION");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__USERS__F3BEEBFF18523BA5");

            entity.ToTable("USERS");

            entity.HasIndex(e => e.Email, "UQ__USERS__161CF724C62929AE").IsUnique();

            entity.HasIndex(e => e.Login, "UQ__USERS__E39E26657281A92F").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("USER_ID");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("EMAIL");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("FULL_NAME");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("LOGIN");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(100)
                .HasColumnName("PASSWORD_HASH");
            entity.Property(e => e.Position)
                .HasMaxLength(50)
                .HasColumnName("POSITION");
            entity.Property(e => e.RoleId).HasColumnName("ROLE_ID");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_USERS_ROLE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
