namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_User_table_add_user_Type : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "UserType", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "UserType");
        }
    }
}
