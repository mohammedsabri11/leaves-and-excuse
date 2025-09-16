namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_Approval_table_rename_table : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Approvals", "StudentId", "dbo.AspNetUsers");
            DropIndex("dbo.Approvals", new[] { "StudentId" });
            CreateTable(
                "dbo.Excuses",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Description = c.String(),
                        ImageName = c.String(),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        UserId = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId);
            
            DropTable("dbo.Approvals");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Approvals",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Description = c.String(),
                        ImageName = c.String(),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        StudentId = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            DropForeignKey("dbo.Excuses", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.Excuses", new[] { "UserId" });
            DropTable("dbo.Excuses");
            CreateIndex("dbo.Approvals", "StudentId");
            AddForeignKey("dbo.Approvals", "StudentId", "dbo.AspNetUsers", "Id");
        }
    }
}
