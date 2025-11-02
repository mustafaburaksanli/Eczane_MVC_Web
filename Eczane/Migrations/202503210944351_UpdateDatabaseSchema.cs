namespace Eczane.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabaseSchema : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Kullanici", "RolID", "dbo.Rol");
            AddColumn("dbo.Kullanici", "Rol_RolID", c => c.Int());
            CreateIndex("dbo.Kullanici", "Rol_RolID");
            AddForeignKey("dbo.Kullanici", "Rol_RolID", "dbo.Rol", "RolID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Kullanici", "Rol_RolID", "dbo.Rol");
            DropIndex("dbo.Kullanici", new[] { "Rol_RolID" });
            DropColumn("dbo.Kullanici", "Rol_RolID");
            AddForeignKey("dbo.Kullanici", "RolID", "dbo.Rol", "RolID", cascadeDelete: true);
        }
    }
}
