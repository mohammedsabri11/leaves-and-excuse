namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_Approval_table_add_status : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Excuses", "Status", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Excuses", "Status");
        }
    }
}
