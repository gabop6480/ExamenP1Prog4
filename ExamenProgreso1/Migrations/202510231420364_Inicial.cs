namespace ExamenProgreso1.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Ataques",
                c => new
                    {
                        IdAtaque = c.Int(nullable: false, identity: true),
                        NombreAtaque = c.String(nullable: false),
                        TipoAtaque = c.String(nullable: false),
                        PoderBase = c.Int(nullable: false),
                        DigimonId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IdAtaque)
                .ForeignKey("dbo.Digimons", t => t.DigimonId, cascadeDelete: true)
                .Index(t => t.DigimonId);
            
            CreateTable(
                "dbo.Digimons",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false),
                        Nivel = c.String(nullable: false),
                        Tipo = c.String(nullable: false),
                        Elemento = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ataques", "DigimonId", "dbo.Digimons");
            DropIndex("dbo.Ataques", new[] { "DigimonId" });
            DropTable("dbo.Digimons");
            DropTable("dbo.Ataques");
        }
    }
}
