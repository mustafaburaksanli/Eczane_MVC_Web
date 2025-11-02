namespace Eczane.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EczaneDB : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Hasta",
                c => new
                    {
                        HastaID = c.Int(nullable: false, identity: true),
                        Ad = c.String(nullable: false, maxLength: 50),
                        Soyad = c.String(nullable: false, maxLength: 50),
                        Telefon = c.String(maxLength: 15),
                        TcNo = c.String(nullable: false, maxLength: 11),
                        Adres = c.String(),
                    })
                .PrimaryKey(t => t.HastaID);
            
            CreateTable(
                "dbo.Recete",
                c => new
                    {
                        ReceteID = c.Int(nullable: false, identity: true),
                        HastaID = c.Int(nullable: false),
                        DoktorAdi = c.String(nullable: false, maxLength: 50),
                        Tarih = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ReceteID)
                .ForeignKey("dbo.Hasta", t => t.HastaID, cascadeDelete: true)
                .Index(t => t.HastaID);
            
            CreateTable(
                "dbo.ReceteDetay",
                c => new
                    {
                        DetayID = c.Int(nullable: false, identity: true),
                        ReceteID = c.Int(nullable: false),
                        IlacID = c.Int(nullable: false),
                        Miktar = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.DetayID)
                .ForeignKey("dbo.Ilac", t => t.IlacID, cascadeDelete: true)
                .ForeignKey("dbo.Recete", t => t.ReceteID, cascadeDelete: true)
                .Index(t => t.ReceteID)
                .Index(t => t.IlacID);
            
            CreateTable(
                "dbo.Ilac",
                c => new
                    {
                        IlacID = c.Int(nullable: false, identity: true),
                        IlacAdi = c.String(nullable: false, maxLength: 100),
                        StokMiktari = c.Int(nullable: false),
                        IlacFiyati = c.Decimal(nullable: false, storeType: "money"),
                    })
                .PrimaryKey(t => t.IlacID);
            
            CreateTable(
                "dbo.Kullanici",
                c => new
                    {
                        KullaniciID = c.Int(nullable: false, identity: true),
                        Ad = c.String(nullable: false, maxLength: 50),
                        Soyad = c.String(nullable: false, maxLength: 50),
                        Email = c.String(nullable: false),
                        Sifre = c.String(nullable: false, maxLength: 100),
                        RolID = c.Int(nullable: false),
                        Rol_RolID = c.Int(),
                    })
                .PrimaryKey(t => t.KullaniciID)
                .ForeignKey("dbo.Rol", t => t.Rol_RolID)
                .ForeignKey("dbo.Rol", t => t.RolID, cascadeDelete: true)
                .Index(t => t.RolID)
                .Index(t => t.Rol_RolID);
            
            CreateTable(
                "dbo.Rol",
                c => new
                    {
                        RolID = c.Int(nullable: false, identity: true),
                        RolAd = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.RolID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Kullanici", "RolID", "dbo.Rol");
            DropForeignKey("dbo.Kullanici", "Rol_RolID", "dbo.Rol");
            DropForeignKey("dbo.ReceteDetay", "ReceteID", "dbo.Recete");
            DropForeignKey("dbo.ReceteDetay", "IlacID", "dbo.Ilac");
            DropForeignKey("dbo.Recete", "HastaID", "dbo.Hasta");
            DropIndex("dbo.Kullanici", new[] { "Rol_RolID" });
            DropIndex("dbo.Kullanici", new[] { "RolID" });
            DropIndex("dbo.ReceteDetay", new[] { "IlacID" });
            DropIndex("dbo.ReceteDetay", new[] { "ReceteID" });
            DropIndex("dbo.Recete", new[] { "HastaID" });
            DropTable("dbo.Rol");
            DropTable("dbo.Kullanici");
            DropTable("dbo.Ilac");
            DropTable("dbo.ReceteDetay");
            DropTable("dbo.Recete");
            DropTable("dbo.Hasta");
        }
    }
}
