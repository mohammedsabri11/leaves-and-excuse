namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_Approval_table_add_date2_Field : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Excuses", "StartDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Excuses", "EndDate", c => c.DateTime(nullable: false));
            DropColumn("dbo.Excuses", "LeaveDate");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Excuses", "LeaveDate", c => c.DateTime(nullable: false));
            DropColumn("dbo.Excuses", "EndDate");
            DropColumn("dbo.Excuses", "StartDate");
        }
    }
}
