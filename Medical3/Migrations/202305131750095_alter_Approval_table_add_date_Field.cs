namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_Approval_table_add_date_Field : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Excuses", "LeaveDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Excuses", "CreatedAt", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Excuses", "CreatedAt");
            DropColumn("dbo.Excuses", "LeaveDate");
        }
    }
}
