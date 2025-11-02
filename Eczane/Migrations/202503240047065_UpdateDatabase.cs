namespace Eczane.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabase : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Kullanici", "RolID", "dbo.Rol");
            DropIndex("dbo.Kullanici", new[] { "RolID" });
            DropIndex("dbo.Kullanici", new[] { "Rol_RolID" });
            DropColumn("dbo.Kullanici", "RolID");
            RenameColumn(table: "dbo.Kullanici", name: "Rol_RolID", newName: "RolID");
            AlterColumn("dbo.Kullanici", "RolID", c => c.Int(nullable: false));
            CreateIndex("dbo.Kullanici", "RolID");
            AddForeignKey("dbo.Kullanici", "RolID", "dbo.Rol", "RolID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Kullanici", "RolID", "dbo.Rol");
            DropIndex("dbo.Kullanici", new[] { "RolID" });
            AlterColumn("dbo.Kullanici", "RolID", c => c.Int());
            RenameColumn(table: "dbo.Kullanici", name: "RolID", newName: "Rol_RolID");
            AddColumn("dbo.Kullanici", "RolID", c => c.Int(nullable: false));
            CreateIndex("dbo.Kullanici", "Rol_RolID");
            CreateIndex("dbo.Kullanici", "RolID");
            AddForeignKey("dbo.Kullanici", "RolID", "dbo.Rol", "RolID", cascadeDelete: true);
        }
    }
}
