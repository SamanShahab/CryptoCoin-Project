using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using WebApplication1.Models;

#nullable disable

namespace WebApplication1.Migrations
{
    [DbContext(typeof(Mydbcontext))]
    partial class MydbcontextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "8.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("WebApplication1.Models.UsersModel", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
                b.Property<string>("Name").IsRequired().HasColumnType("text");
                b.Property<string>("Email").IsRequired().HasColumnType("text");
                b.Property<string>("Password").IsRequired().HasColumnType("text");
                b.Property<string>("Gender").IsRequired().HasColumnType("text");
                b.Property<string>("Contact").IsRequired().HasColumnType("text");
                b.Property<string>("PostalCode").IsRequired().HasColumnType("text");
                b.Property<string>("Address").IsRequired().HasColumnType("text");
                b.Property<string>("Status").HasColumnType("text");
                b.Property<string>("AccountNumber").HasColumnType("text");
                b.Property<float?>("Balance").HasColumnType("real");
                b.HasKey("Id");
                b.ToTable("Users");
            });

            modelBuilder.Entity("WebApplication1.Models.TransactionModel", b =>
            {
                b.Property<int>("TId").ValueGeneratedOnAdd().HasColumnType("integer");
                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("TId"));
                b.Property<string>("BankName").IsRequired().HasColumnType("text");
                b.Property<string>("AccountNumber").IsRequired().HasColumnType("text");
                b.Property<string>("Reason").IsRequired().HasColumnType("text");
                b.Property<int>("Amount").HasColumnType("integer");
                b.Property<int>("Code").HasColumnType("integer");
                b.Property<DateTime>("Date").HasColumnType("timestamp with time zone");
                b.HasKey("TId");
                b.ToTable("Transaction");
            });
        }
    }
}
