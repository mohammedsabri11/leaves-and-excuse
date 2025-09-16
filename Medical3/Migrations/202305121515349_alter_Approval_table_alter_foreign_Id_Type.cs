namespace Medical3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class alter_Approval_table_alter_foreign_Id_Type : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Excuses", "StudentId", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Excuses", "StudentId", c => c.Int(nullable: false));
        }
    }
}
