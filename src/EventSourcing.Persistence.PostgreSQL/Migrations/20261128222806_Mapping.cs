using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flensrocker.EventSourcing.Persistence.PostgreSQL.Migrations
{
  /// <inheritdoc />
  public partial class Mapping : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable(
        name: "Mapping",
        schema: "EventSourcing",
        columns: table => new
        {
          MappingId = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
          TenantId = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
          StreamType = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
          StreamId = table.Column<Guid>(type: "uuid", nullable: false),
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Mapping", x => new
          {
            x.MappingId,
            x.TenantId,
            x.StreamType,
          });
        }
      );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(name: "Mapping", schema: "EventSourcing");
    }
  }
}
