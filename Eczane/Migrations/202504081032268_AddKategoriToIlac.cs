namespace Eczane.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddKategoriToIlac : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Kategori",
                c => new
                    {
                        KategoriID = c.Int(nullable: false, identity: true),
                        KategoriAdi = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.KategoriID);
            
            AddColumn("dbo.Ilac", "KategoriID", c => c.Int(nullable: false));
            AddColumn("dbo.Ilac", "SonKullanmaTarihi", c => c.DateTime(nullable: false));
            CreateIndex("dbo.Ilac", "KategoriID");
            AddForeignKey("dbo.Ilac", "KategoriID", "dbo.Kategori", "KategoriID", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ilac", "KategoriID", "dbo.Kategori");
            DropIndex("dbo.Ilac", new[] { "KategoriID" });
            DropColumn("dbo.Ilac", "SonKullanmaTarihi");
            DropColumn("dbo.Ilac", "KategoriID");
            DropTable("dbo.Kategori");
        }
    }
}
