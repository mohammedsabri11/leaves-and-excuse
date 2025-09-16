namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_Approval_table_alter_foreign_Id_Type2 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Excuses", "StudentId", c => c.String(maxLength: 128));
            CreateIndex("dbo.Excuses", "StudentId");
            AddForeignKey("dbo.Excuses", "StudentId", "dbo.AspNetUsers", "Id");
            DropColumn("dbo.Excuses", "Student_UserName");
            DropColumn("dbo.Excuses", "Student_UserType");
            DropColumn("dbo.Excuses", "Student_Email");
            DropColumn("dbo.Excuses", "Student_Password");
            DropColumn("dbo.Excuses", "Student_ConfirmPassword");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Excuses", "Student_ConfirmPassword", c => c.String());
            AddColumn("dbo.Excuses", "Student_Password", c => c.String(nullable: false, maxLength: 100));
            AddColumn("dbo.Excuses", "Student_Email", c => c.String(nullable: false));
            AddColumn("dbo.Excuses", "Student_UserType", c => c.String(nullable: false));
            AddColumn("dbo.Excuses", "Student_UserName", c => c.String(nullable: false));
            DropForeignKey("dbo.Excuses", "StudentId", "dbo.AspNetUsers");
            DropIndex("dbo.Excuses", new[] { "StudentId" });
            AlterColumn("dbo.Excuses", "StudentId", c => c.String());
        }
    }
}
