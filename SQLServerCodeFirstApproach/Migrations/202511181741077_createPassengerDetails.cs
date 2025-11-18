namespace SQLServerCodeFirstApproach.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class createPassengerDetails : DbMigration
    {
        public override void Up()
        {
            // this is already in DB
            //CreateTable(
            //    "dbo.FLIGHT_DETAILS",
            //    c => new
            //        {
            //            FLIGHT_NUMBER = c.Int(nullable: false),
            //            FLIGHT_NAME = c.String(maxLength: 50, fixedLength: true),
            //            SOURCE = c.String(maxLength: 50, fixedLength: true),
            //            DESTINATION = c.String(maxLength: 50, fixedLength: true),
            //        })
            //    .PrimaryKey(t => t.FLIGHT_NUMBER);
            
            CreateTable(
                "dbo.PassengerDetails",
                c => new
                    {
                        PASSENGER_NUMBER = c.Int(nullable: false),
                        PASSENGER_NAME = c.String(maxLength: 50),
                        ADDRESS = c.String(maxLength: 50),
                        CONTACT = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.PASSENGER_NUMBER);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.PassengerDetails");
            DropTable("dbo.FLIGHT_DETAILS");
        }
    }
}
