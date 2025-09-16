namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_User_table_add_IsActivated_Field : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "IsActivated", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "IsActivated");
        }
    }
}
