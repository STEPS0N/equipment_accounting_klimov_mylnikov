using models_library.Models;
using Microsoft.EntityFrameworkCore;

namespace api_equipment_accounting.DbConfig
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<EquipmentType> EquipmentTypes => Set<EquipmentType>();
        public DbSet<Equipment> Equipment => Set<Equipment>();
        public DbSet<EquipmentMovement> EquipmentMovements => Set<EquipmentMovement>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // 1. Типы оборудования
            mb.Entity<EquipmentType>(e =>
            {
                e.ToTable("equipment_types");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
                e.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });

            // 2. Оборудование
            mb.Entity<Equipment>(e =>
            {
                e.ToTable("equipment");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
                e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
                e.Property(x => x.InventoryNumber).HasColumnName("inventory_number").HasMaxLength(50).IsRequired();
                e.Property(x => x.EquipmentTypeId).HasColumnName("equipment_type_id");

                e.Property(x => x.ImageUrl).HasColumnName("image_url").HasMaxLength(500);
                e.Property(x => x.ImageSource)
                 .HasColumnName("image_source")
                 .HasConversion<string>()
                 .HasMaxLength(20);

                e.Property(x => x.CurrentRoomId).HasColumnName("current_room_id");
                e.Property(x => x.CurrentMolId).HasColumnName("current_mol_id");

                e.Property(x => x.Characteristics).HasColumnName("characteristics");
                e.Property(x => x.CommissionedAt).HasColumnName("commissioned_at");

                e.Property(x => x.Status)
                 .HasColumnName("status")
                 .HasConversion<string>()
                 .HasMaxLength(20);

                e.Property(x => x.Comment).HasColumnName("comment");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.UpdatedAt).HasColumnName("updated_at");

                e.HasIndex(x => x.InventoryNumber).IsUnique();
                e.HasIndex(x => x.CurrentRoomId);
                e.HasIndex(x => x.CurrentMolId);

                e.HasOne(x => x.EquipmentType)
                 .WithMany(t => t.Equipment)
                 .HasForeignKey(x => x.EquipmentTypeId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // 3. История перемещений
            mb.Entity<EquipmentMovement>(e =>
            {
                e.ToTable("equipment_movements");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
                e.Property(x => x.EquipmentId).HasColumnName("equipment_id");
                e.Property(x => x.OldRoomId).HasColumnName("old_room_id");
                e.Property(x => x.NewRoomId).HasColumnName("new_room_id");
                e.Property(x => x.OldMolId).HasColumnName("old_mol_id");
                e.Property(x => x.NewMolId).HasColumnName("new_mol_id");
                e.Property(x => x.Basis).HasColumnName("basis").HasMaxLength(255);
                e.Property(x => x.MovedAt).HasColumnName("moved_at");

                e.HasOne(x => x.Equipment)
                 .WithMany(x => x.Movements)
                 .HasForeignKey(x => x.EquipmentId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // 4. Журнал действий
            mb.Entity<AuditLog>(e =>
            {
                e.ToTable("audit_log");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
                e.Property(x => x.UserId).HasColumnName("user_id");
                e.Property(x => x.Action).HasColumnName("action").HasMaxLength(100).IsRequired();
                e.Property(x => x.EntityType).HasColumnName("entity_type").HasMaxLength(50).IsRequired();
                e.Property(x => x.EntityId).HasColumnName("entity_id");
                e.Property(x => x.Details).HasColumnName("details").HasColumnType("text");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
            });

            mb.Entity<UserRole>(e =>
            {
                e.ToTable("user_roles");
                e.HasKey(x => x.UserId);
                e.Property(x => x.UserId).HasColumnName("user_id");
                e.Property(x => x.Role).HasColumnName("role").HasMaxLength(20).IsRequired();
            });
        }
    }
}
