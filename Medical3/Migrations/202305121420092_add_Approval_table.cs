namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_Approval_table : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Excuses",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Description = c.String(),
                        ImageName = c.String(),
                        StudentId = c.Int(nullable: false),
                        Student_UserName = c.String(nullable: false),
                        Student_UserType = c.String(nullable: false),
                        Student_Email = c.String(nullable: false),
                        Student_Password = c.String(nullable: false, maxLength: 100),
                        Student_ConfirmPassword = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Excuses");
        }
    }
}
